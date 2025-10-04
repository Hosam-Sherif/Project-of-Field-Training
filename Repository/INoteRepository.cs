using Project_of_Field_Training.Models;

namespace Project_of_Field_Training.Repository
{
    public interface INoteRepository
    {
        public void AddNote(int studentId , int AdminId , string content);
        public void Delete(int id);
        public List<AdminStudentNote> GetNode(int adminId, int studentId);
    }
}