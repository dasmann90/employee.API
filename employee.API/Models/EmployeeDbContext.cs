using Microsoft.EntityFrameworkCore;

namespace employee.API.Models
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<EmployeeModel> EmployeeModels { get; set; }
    }
}
