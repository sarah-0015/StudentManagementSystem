using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        [Range(1, int.MaxValue)]
        public int ID { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Course { get; set; } = "";

        [Range(1, 100)]
        public int Age { get; set; }
    }
}