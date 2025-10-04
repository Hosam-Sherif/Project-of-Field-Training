namespace Project_of_Field_Training.Models
{
    public class Faculty
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Department> Departments { get; set; } = new List<Department>();
       // public List<Student> Students { get; set; } = new List<Student>();
        public List<Administration> administrations {  get; set; } = new List<Administration>();
    }
}
