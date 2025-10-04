using Microsoft.AspNetCore.Identity;

namespace Project_of_Field_Training.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string National_ID { get; set; }
    }
}
