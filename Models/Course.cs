using System.ComponentModel.DataAnnotations;

namespace StudentWeb.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        [Required]
        public string? Title { get; set; }
        [Required]
        public int Credits { get; set; }
        public string? Description { get; set; }
    }
}
