using Microsoft.EntityFrameworkCore;

namespace Project_of_Field_Training.Models
{
    public class AdminStudentNote
    {
        public int Id { get; set; }
        public int Administration_Id { get; set; }
        public int Student_Id { get; set; }
        
        public Student? student { get; set; }
        public Administration? administration { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsSeen { get; set; } = false;
    }
}
