using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SwaggerJWT.Models;
using Microsoft.AspNetCore.Authorization;

namespace SwaggerJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JWTController : ControllerBase
    {
        private readonly IConfiguration configuration;
        private readonly ApplicationDbContext context;

        public JWTController(IConfiguration configuration, ApplicationDbContext context)
        {
            this.configuration = configuration;
            this.context = context;
        }

        [HttpPost("Register")]

        public IActionResult Register(UserDTO userDTO)
        {
            var emailCount = context.Users.Count(u=>u.Email == userDTO.Email);
            if(emailCount > 0)
            {
                ModelState.AddModelError("Email", "This Email address is already used");
                return BadRequest(ModelState);
            }

            var passwordHasher = new PasswordHasher<User>();
            var hashedPassword = passwordHasher.HashPassword(new User(), userDTO.Password);

            User user = new User()
            {
                FirstName = userDTO.FirstName,
                LastName = userDTO.LastName,
                Email = userDTO.Email,
                Phone = userDTO.Phone ?? "",
                Address = userDTO.Address,
                Password = hashedPassword,
                Role = "client",
                CreatedAt = DateTime.Now
            };

            context.Users.Add(user);
            context.SaveChanges();

            var jwt = CreateJWToken(user);
            UserProfileDTO userProfileDTO = new UserProfileDTO()
            {
                id = user.id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone= user.Phone,
                Address = user.Address,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };

            var response = new
            {
                Token = jwt,
                User = userProfileDTO
            };

            return Ok(response);
        }

        [HttpPost("Login")]

        public IActionResult Login(LoginDTO loginDTO)
        {
            var user = context.Users.FirstOrDefault(u=>u.Email == loginDTO.email);
            if(user== null)
            {
                ModelState.AddModelError("Error", "Email doesn't exist");
                return BadRequest(ModelState);
            }

            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(new User(), user.Password, loginDTO.password);
            if(result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("Password", "Wrong Password");
                return BadRequest(ModelState);
            }
            var jwt = CreateJWToken(user);

            UserProfileDTO userProfileDTO = new UserProfileDTO()
            {
                id = user.id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };

            var response = new
            {
                Token = jwt,
                User = userProfileDTO
            };

            return Ok(response);
        }

        [HttpGet("TestToken")]
        public IActionResult TestToken()
        {
            User user = new User() { id = 2, Role = "admin" };
            string jwt = CreateJWToken(user);
            var response = new { JWToken = jwt };
            return Ok(response);
        }
        private string CreateJWToken(User user)
        {
            List<Claim> claims = new List<Claim>()
            {
                new Claim("id",""+user.id),
                new Claim("role",user.Role)
            };

            string strkey = configuration["JwtSettings:Key"]!;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(strkey));

            var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha512);

            var token = new JwtSecurityToken(
                issuer: configuration["JwtSettings:Issuer"],
                audience: configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
                );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }

        [Authorize(Roles = "admin")]
        [HttpPut("MakeAdmin")]

        public IActionResult MakeAdmin(MakeAdminDTO makeAdminDTO)
        {
            var user = context.Users.FirstOrDefault(u => u.Email == makeAdminDTO.email);
            if (user == null)
            {
                ModelState.AddModelError("Error", "Email doesn't exist");
                return BadRequest(ModelState);
            }
            user.Role = makeAdminDTO.Role;
            context.Users.Update(user);
            context.SaveChanges();

            UserProfileDTO userProfileDTO = new UserProfileDTO()
            {
                id = user.id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };

            return Ok(userProfileDTO);
        }


        [Authorize]
        [HttpGet("AuthorizeAuthenticatedUser")]

        public IActionResult AuthorizeAuthenticatedUsers()
        {
            return Ok("You are Authorized");
        }

        [Authorize(Roles ="admin")]
        [HttpGet("AuthorizeAdmin")]

        public IActionResult AuthorizeAdmin()
        {
            return Ok("You are Authorized");
        }
    }
}
