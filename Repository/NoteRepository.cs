using Project_of_Field_Training.Models;

namespace Project_of_Field_Training.Repository
{
    public class NoteRepository: INoteRepository
    {
        AppDbContext context;
        public NoteRepository(AppDbContext _context)
        {
            context = _context;
        }

        public List<AdminStudentNote> GetNode(int adminId , int studentId)
        {
            return context.adminStudentNotes.Where(x => x.Administration_Id == adminId && x.Student_Id == studentId).ToList();
        }

        public void AddNote(int studentId, int AdminId , string content)
        {
            AdminStudentNote note = new AdminStudentNote();
            note.Student_Id = studentId;
            note.Administration_Id = AdminId;
            note.Notes = content;
            context.adminStudentNotes.Add(note);

            var student = context.Students.FirstOrDefault(x => x.Id == studentId);
            student.Status = false;
            context.SaveChanges();
        }
        public void Delete(int id)
        {
            AdminStudentNote note = context.adminStudentNotes.FirstOrDefault(x => x.Id == id);
            Student student = context.Students.FirstOrDefault(x => x.Id == note.Student_Id);
            context.adminStudentNotes.Remove(note);
            context.SaveChanges();
            if (context.adminStudentNotes.FirstOrDefault(x => x.Student_Id == student.Id) == null) student.Status = true;
            context.SaveChanges();
        }
    }
}
