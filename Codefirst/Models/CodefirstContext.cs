using Microsoft.EntityFrameworkCore;

namespace Codefirst.Models
{
    public class CodefirstContext : DbContext
    {
        public CodefirstContext(DbContextOptions<CodefirstContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}
