namespace StudentWeb.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public virtual Student? Student { get; set; } = default!; //navigation properties
        public virtual Course? Course { get; set; } = default!;

    }
}
