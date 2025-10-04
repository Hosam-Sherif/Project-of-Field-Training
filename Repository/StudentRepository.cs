using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Signing;
using Project_of_Field_Training.Models;

namespace Project_of_Field_Training.Repository
{
    public class StudentRepository: IStudentRepository
    {
         AppDbContext context;
        public StudentRepository(AppDbContext _context)
        {
            context = _context;
        }

        public  Student GetByNational_Id(string nationalId)
        {
            Student student = context.Students.Include(x =>x.adminStudentNotes).FirstOrDefault(x => x.National_Id == nationalId);
            return student;
        }
        public bool CheckOnComplete(Student student)
        {
            return context.adminStudentNotes.Count(x => x.Student_Id == student.Id) > 0;
        }

        public void AddStudent(Student student)
        {
             student.Dept_Id = 1;
             context.Students.Add(student);
             context.SaveChanges();
        }
        public void Delete(List<int> Students_Id)
        {
            var studentsToDelete = context.Students.Where(s => Students_Id.Contains(s.Id)).ToList();

            context.RemoveRange(studentsToDelete);
            context.SaveChanges();
        }

        public List<Student> SearchOnStudent(string Search)
        {
            List<Student> students = context.Students.ToList();

            if(!string.IsNullOrWhiteSpace(Search))
            {
                students = students.Where(s => s.University_Id == Search
                || s.National_Id == Search || s.Name == Search).ToList();
            }
            return students;
        }
        public List<Student> GetAll()
        {
            return context.Students.Include(x => x.adminStudentNotes).ToList();
        }
        public List<Student> GetByIds(List<int> ids)
        {
            return context.Students.Include(x => x.adminStudentNotes).ToList();
        }
       
        public void ChangeAddress(int id , string NewAddress)
        {
            Student student = context.Students.FirstOrDefault(x => x.Id == id);
            student.Address = NewAddress;
            context.SaveChanges();
        }
    }
}
