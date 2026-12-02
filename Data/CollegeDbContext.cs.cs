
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
        public DbSet<Student> Students { get; set; }
        public DbSet<Faculty> FacultyMembers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)//has 1 student id
                .WithMany()//with many enrollment records
                .HasForeignKey(e => e.StudentId)//id is foreign key
                .OnDelete(DeleteBehavior.NoAction);//not to delete directly

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)//has 1 course
                .WithMany()//many enrollment rec,
                .HasForeignKey(e => e.CourseId)//its foreign key
                .OnDelete(DeleteBehavior.NoAction);//not delete directly
        }
    }
}
