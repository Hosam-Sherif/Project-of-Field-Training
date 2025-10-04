using System.ComponentModel.DataAnnotations;

namespace Project_of_Field_Training.ViewModels
{
    public class RoleViewModel
    {
        [Required]
        public string RoleName { get; set; }
        public string? UserName { get; set; }
    }
}
