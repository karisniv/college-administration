
using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Models;

namespace CollegeAdministrationAPI.Data
{
    public class CollegeDbContext : DbContext
    {
        public CollegeDbContext(
            DbContextOptions<CollegeDbContext> options)
            : base(options)
        {


        }
        public DbSet<Department> Departments { get; set; }
    }
}
