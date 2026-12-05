using Microsoft.EntityFrameworkCore;
using StudentsApp.Models;

namespace StudentsApp.Data
{
    public class StudentsDbContext : DbContext
    {
        public StudentsDbContext(DbContextOptions<StudentsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}
