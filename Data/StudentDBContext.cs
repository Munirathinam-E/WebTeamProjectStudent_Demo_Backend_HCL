using Microsoft.EntityFrameworkCore;
using WebTeamProjectStudent.Models;
namespace WebTeamProjectStudent.Data
{
    public class StudentDBContext:DbContext
    {
        public StudentDBContext(DbContextOptions<StudentDBContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
    }
}
