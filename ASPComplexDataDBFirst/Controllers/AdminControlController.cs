using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ASPComplexDataDBFirst.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminControlController : Controller
    {
        
        UserManager<IdentityUser> _usermanager;
        RoleManager<IdentityRole> _rolemanager;

        public AdminControlController(UserManager<IdentityUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            _usermanager = userManager;
            _rolemanager = roleManager;
        }

        public IActionResult ModifyAccess()
        {
            var users = _usermanager.Users.ToList();
            var roles = _rolemanager.Roles.Select(r=>r.Name).ToList();

            ViewBag.Users = users;
            ViewBag.Roles = roles;

            return View();

        }

        [HttpPost]

        public async Task<IActionResult> ModifyAccess(string userEmail,string role)
        {
            if(userEmail == null || role == null)
            {
                ModelState.AddModelError("", "How do you think you can change without selecting. Please use brain");
                return RedirectToAction(nameof(ModifyAccess));
            }

            var user = await _usermanager.FindByEmailAsync(userEmail);
            if(user == null)
            {
                return NotFound();
            }

            var userRoles = await _usermanager.GetRolesAsync(user);
            var removeRes = await _usermanager.RemoveFromRolesAsync(user, userRoles);

            if(! removeRes.Succeeded)
            {
                ModelState.AddModelError("", "Failed to remove");
                return RedirectToAction(nameof(ModifyAccess));
            }

            var addRes = await _usermanager.AddToRoleAsync(user, role);

            if(!addRes.Succeeded)
            {
                ModelState.AddModelError("", "Failed to Modify the Access");
                return RedirectToAction(nameof(ModifyAccess));
            }

            TempData["Message"] = $"User role updated successfully to {role}";
            return RedirectToAction(nameof(ModifyAccess));
        }
    }
}
