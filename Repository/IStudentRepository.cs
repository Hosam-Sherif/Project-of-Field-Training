using Project_of_Field_Training.Models;

namespace Project_of_Field_Training.Repository
{
    public interface IStudentRepository
    {
        public Student GetByNational_Id(string national_id);
        public bool CheckOnComplete(Student student);
        public void AddStudent(Student student);
        public void Delete(List<int> Students_Id);

        public List<Student> SearchOnStudent(string Search);
        public List<Student> GetAll();
        public List<Student> GetByIds(List<int> ids);
        public void ChangeAddress(int id , string content);
    }
}
