using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_of_Field_Training.Models;
using Project_of_Field_Training.Repository;
using Project_of_Field_Training.ViewModels;
using System.Security.Claims;

namespace Project_of_Field_Training.Controllers
{
    [Authorize(Roles ="Admin , Student_Affair , Stuff")]
    public class AdministrationController : Controller
	{
        private readonly UserManager<ApplicationUser> userManager;
        IStudentRepository? studentRepo;
        IAdministrationRepository? adminRepo;
        INoteRepository? noteRepo;
        public AdministrationController(UserManager<ApplicationUser> _userManager , INoteRepository _noteRepo,
            IStudentRepository _stdRepo, IAdministrationRepository _administrationRepository)
        {
            noteRepo = _noteRepo;
            userManager = _userManager;
            studentRepo = _stdRepo;
            adminRepo = _administrationRepository;
        }
        public IActionResult Index()
		{
            //string admin_Id = User.Identity.Name;
            //int AdminId = adminRepo.GetByNational_Id(admin_Id).Id;
            //ViewBag.AdminId = adminRepo.GetById(AdminId);
            ViewBag.Students = studentRepo.GetAll();
            ViewBag.Administration = adminRepo.GetAll();
            return View();
		}
        #region Add Administration
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAdministration(Administration administration)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "يرجي ملئ جميع البيانات";
                TempData["ShowAdministrationForm"] = true;
                return RedirectToAction("Index");
            }

            ApplicationUser appUser = new ApplicationUser();
            appUser.UserName = administration.UserName;
            appUser.PasswordHash = administration.Password;
            appUser.National_ID = administration.UserName;
            IdentityResult result = await userManager.CreateAsync(appUser, appUser.PasswordHash);
            if (result.Succeeded)
            {
                //adminRepo!.AddAdministration(administration);
                var user = await userManager.FindByNameAsync(administration.UserName);

                await userManager.AddToRoleAsync(user, "Admin");
                TempData["SuccessMessage"] = "تمت إضافة الإدارة بنجاح.";
                TempData["ShowAdministrationForm"] = false;
                TempData["ShowAdministrationsTable"] = true;
            }
            else
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return RedirectToAction("Index");

        }
        #endregion

        #region Delete Student/s
        [HttpPost]
        public async Task<IActionResult> DeleteSelected([FromBody] List<int> Students_Id)
        {
            List<Student> students = studentRepo.GetByIds(Students_Id);
            List<Task> deleteTasks = new List<Task>();

            foreach (var student in students)
            {
                ApplicationUser StudentUser = await userManager.FindByNameAsync(student.National_Id);
                if (StudentUser != null)
                {
                    deleteTasks.Add(userManager.DeleteAsync(StudentUser));
                }
            }

            await Task.WhenAll(deleteTasks); // Ensuring async deletions happen in parallel
            studentRepo.Delete(Students_Id);

            return Ok();
        }
        #endregion

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStudent(Student student)
        {
            student.Status = true;

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "يرجى تعبئة جميع الحقول بشكل صحيح.";
                TempData["ShowStudentForm"] = true;
                return RedirectToAction("Index");
            }
            ApplicationUser appUser = new ApplicationUser();
            appUser.UserName = student.National_Id;
            appUser.PasswordHash = student.National_Id;
            appUser.National_ID = student.National_Id;
            IdentityResult result = await userManager.CreateAsync(appUser, appUser.PasswordHash);
            if (result.Succeeded)
            {
                studentRepo!.AddStudent(student);

                var user = await userManager.FindByNameAsync(student.National_Id);

                await userManager.AddToRoleAsync(user, "Student");
                TempData["SuccessMessage"] = "تمت إضافة الطالب بنجاح.";
                TempData["ShowStudentForm"] = false;
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return RedirectToAction("Index");
        }
        #region Search
        [HttpGet]
        public IActionResult Search(string searchString)
        {
            var students = studentRepo.SearchOnStudent(searchString);

            ViewBag.Students = students;
            ViewBag.Administration = adminRepo.GetAll();

            ViewBag.SearchString = searchString;

            TempData["ShowStudentForm"] = TempData["ShowStudentForm"] ?? false;
            TempData["ShowAdministrationForm"] = TempData["ShowAdministrationForm"] ?? false;
            TempData["ShowAdministrationsTable"] = TempData["ShowAdministrationsTable"] ?? true;

            return View("Index" , "Administration");
        }
        #endregion

        #region Delete Adminstration
        [HttpPost]

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSelectedAdministrations(string selectedIds)
        {
            if (!string.IsNullOrWhiteSpace(selectedIds))
            {
                int id = int.Parse(selectedIds); 
                var Name = adminRepo.GetById(id).UserName;
                adminRepo.Delete(id);
                
                ApplicationUser AdminUser = await userManager.FindByNameAsync(Name);
                IdentityResult result = await userManager.DeleteAsync(AdminUser);

                if(result.Succeeded)return Ok();
            }
            return BadRequest("فشل الحذف!");
        }
        #endregion


        #region AddNote
        [HttpPost]
        public IActionResult AddNote([FromBody] NoteViewModel model)
        {
            string admin_Id =  User.Identity.Name;
            int AdminId = adminRepo.GetByNational_Id(admin_Id).Id;
            if (ModelState.IsValid)
            {
                var student = studentRepo.GetByNational_Id(model.National_Id);
                if (student == null)
                {
                    return BadRequest(new { success = false, message = "هذا الطالب غير موجود" });
                }
                noteRepo.AddNote(student.Id, AdminId, model.Notes);
                
                return Ok(new { success = true, message = "تمت إضافة الملاحظة بنجاح" });
            }

            return BadRequest(new { success = false, message = "هناك خطأ في الإدخال" });
        }
        #endregion
        [HttpDelete]
        public IActionResult DeleteNote(int id)
        {
            noteRepo.Delete(id);
            return Ok();
        }
    }
    
}
