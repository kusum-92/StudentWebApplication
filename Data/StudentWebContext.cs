using Microsoft.EntityFrameworkCore;
using StudentWeb.Models;

namespace StudentWeb.Data
{
    public class StudentWebContext :DbContext
    {
        public StudentWebContext(DbContextOptions<StudentWebContext> options):base(options) { }

        public DbSet<Student> Students { get; set; } = default!;
        public DbSet<Course> Courses { get; set; } = default!;
        public DbSet<Enrollment> Enrollments { get; set; } = default!; 
    }
}
