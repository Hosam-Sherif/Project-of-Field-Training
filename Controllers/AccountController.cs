using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NuGet.Configuration;
using Project_of_Field_Training.Models;
using Project_of_Field_Training.Repository;
using Project_of_Field_Training.ViewModels;
using System.Security.Claims;

namespace Project_of_Field_Training.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IStudentRepository studentRepository;

        public AccountController
            (IStudentRepository _stdRepo , UserManager<ApplicationUser> _userManager , SignInManager<ApplicationUser> _signInManager)
        {
            studentRepository = _stdRepo;
            userManager = _userManager;
            signInManager = _signInManager;
        }
        
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginUserViewModel userVM)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = await userManager.FindByNameAsync(userVM.UserName);
                if (user != null)
                {
                    bool found = await userManager.CheckPasswordAsync(user, userVM.Password);
                    if (found)
                    {
                        bool isStudent = await userManager.IsInRoleAsync(user, "Student");
                        if (isStudent)
                        {
                            Student student = studentRepository.GetByNational_Id(userVM.UserName);
                            List<Claim> claims = new List<Claim>
                            {
                                    new Claim("MyName", student.Name),
                                    new Claim("National_Id" , student.National_Id),
                                    new Claim("University_Id" , student.University_Id),
                                    new Claim("Phone", student.Phone),
                                    new Claim("Address", student.Address),
                                    new Claim("StdYear" , student.StdYear.ToString())
                            };
                            string check = "مكتمل";

                            if (studentRepository.CheckOnComplete(student)) check = "غير مكتمل";
                            claims.Add(new Claim("Complete", check));
                            await signInManager.SignInWithClaimsAsync(user, userVM.RememberMe, claims);
                            return RedirectToAction("Index", "Student");
                        }
                        else
                        {
                            await signInManager.SignInAsync(user, isPersistent: userVM.RememberMe);
                            return RedirectToAction("Index", "Administration");
                        }
                    }
                }
                ModelState.AddModelError("", "بيانات التسجيل غير صحيحه");
            }
            return View(userVM);
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

    }
}
