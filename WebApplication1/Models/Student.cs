using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; }

        [Range(17, 100, ErrorMessage = "Full name is required")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Group name is required")]
        public string GroupName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
