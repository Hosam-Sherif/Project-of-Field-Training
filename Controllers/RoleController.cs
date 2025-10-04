using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Project_of_Field_Training.Models;
using Project_of_Field_Training.ViewModels;

namespace Project_of_Field_Training.Controllers
{
    //[Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;
        public RoleController(RoleManager<IdentityRole> _roleManager , UserManager<ApplicationUser> _userManager)
        {
            roleManager = _roleManager;
            userManager = _userManager;
        }
        [HttpGet]
        public IActionResult Index()
        {
            List<string> roles = new List<string>();
            foreach(var role in roleManager.Roles)
            {
                roles.Add(role.Name);
            }
            return View(roles);
        }
        [HttpGet]
        public IActionResult AssingRoleToUser()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssingRoleToUser(RoleViewModel roleVM)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByNameAsync(roleVM.UserName);
                if (user == null)
                {
                    ModelState.AddModelError("", "User not found");
                    return View(roleVM);
                }

                bool roleExists = await roleManager.RoleExistsAsync(roleVM.RoleName);
                if (!roleExists)
                {
                    ModelState.AddModelError("", "Role does not exist");
                    return View(roleVM);
                }

                IdentityResult result = await userManager.AddToRoleAsync(user, roleVM.RoleName);
                if (result.Succeeded)
                {
                    ViewBag.Message = "Role assigned successfully";
                    return View(roleVM);
                }
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View(roleVM);
        }

        [HttpGet]
        public IActionResult AddRole()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRole(RoleViewModel newRole)
        {
            if(ModelState.IsValid)
            {
                IdentityRole role = new IdentityRole();
                role.Name = newRole.RoleName;
                IdentityResult result = await roleManager.CreateAsync(role);

                if(result.Succeeded)
                {
                    return View("AddRole", new RoleViewModel());
                }
                else
                {
                    ModelState.AddModelError("", "This Role Already exist");
                }
            }
            return View(new RoleViewModel());
        }
    }
}
