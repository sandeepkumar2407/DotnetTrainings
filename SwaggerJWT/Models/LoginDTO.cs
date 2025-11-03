using System.ComponentModel.DataAnnotations;

namespace SwaggerJWT.Models
{
    public class LoginDTO
    {
        [Required, EmailAddress, MaxLength(100)]
        public string email { get; set; }

        [Required, MinLength(8), MaxLength(100)]
        public string password { get; set; }
    }
}
