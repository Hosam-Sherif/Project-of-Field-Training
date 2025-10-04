using System.ComponentModel.DataAnnotations;

namespace Project_of_Field_Training.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string National_Id { get; set; }
        public string Name { get; set; }
        public bool?  Status { get; set; }
        [Length(11 , 11)]
        public string Phone {  get; set; }
        public string Address { get; set; }

        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }
        public int StdYear { get; set; }
        public string University_Id { get; set; }
        public int? Dept_Id {  get; set; }
        public Department? department { get; set; }
        //public int Faculty_Id { get; set; }
        //public  Faculty? faculty { get; set; }
        public List<AdminStudentNote> adminStudentNotes { get; set; } = new List<AdminStudentNote>();
    }
}
