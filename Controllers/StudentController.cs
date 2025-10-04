using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project_of_Field_Training.Models;
using Project_of_Field_Training.Repository;

namespace Project_of_Field_Training.Controllers
{
    public class StudentController : Controller
    {
        IStudentRepository ?studentRepository;
        IAdministrationRepository? adminRepo;
        INoteRepository? noteRepo;

        public StudentController(IStudentRepository _stdRepo, IAdministrationRepository _administrationRepository, INoteRepository? _noteRepo)
        {
            studentRepository = _stdRepo;
            adminRepo = _administrationRepository;
            noteRepo = _noteRepo;
        }
        [Authorize]
        public IActionResult Index()
        {
            string UserName = User.Identity.Name;
            int id = studentRepository.GetByNational_Id(UserName).Id;
            ViewBag.NotesOfStudentAffair = noteRepo.GetNode(1006, id);
            ViewBag.NotesOfLibrary = noteRepo.GetNode(1007, id);
            string All = "مكتمل";
            string Library = "مكتمل";
            string Student_Affair = "مكتمل";
            if (noteRepo.GetNode(1006, id) != null || noteRepo.GetNode(1007, id) != null) All = "غير مكتمل";
            if(noteRepo.GetNode(1006, id) != null) Student_Affair = "غير مكتمل";
            //if (noteRepo.GetNode(1007, id) != null) Library = "غير مكتمل";
            ViewBag.All = All;
            ViewBag.Library = Library;
            ViewBag.Student_Affair = Student_Affair;
            ViewBag.administratoins = adminRepo.GetAll();
            return View();
        }

        public IActionResult ChangeAddress([FromBody] string NewAddress)
        {
            string UserName = User.Identity.Name;
            int id = studentRepository.GetByNational_Id(UserName).Id;
            studentRepository.ChangeAddress(id , NewAddress);
            return RedirectToAction("Index");
        }
        public IActionResult Docs()
        {
            return View("Docs", "Student");
        }

        public class ClearanceController : Controller
        {
            public ActionResult Index()
            {
                // ده لو عندك صفحة عرض عادية
                return View();
            }

            public ActionResult Print()
            {
                // هنا بترجع View الطباعة
                return View();
            }
        }

    }
}
