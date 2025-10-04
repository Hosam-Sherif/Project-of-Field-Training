namespace Project_of_Field_Training.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Faculty_Id { get; set; }
        public Faculty? faculty { get; set; }
        public List<Student> students { get; set; } = new List<Student>();
    }
}
