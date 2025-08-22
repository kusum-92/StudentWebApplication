using System.ComponentModel.DataAnnotations;

namespace StudentWeb.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        public string? Name { get; set; }
        [EmailAddress]
        public string? Email { get; set; }

        public string? Address { get; set; }
    }
}
