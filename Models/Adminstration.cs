using System.ComponentModel.DataAnnotations;

namespace Project_of_Field_Training.Models
{
    public class Administration
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Faculty_Id { get; set; }
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public Faculty? faculty { get; set; }
        public List<AdminStudentNote> adminStudentNotes { get; set; } = new List<AdminStudentNote>();   
    }
}
