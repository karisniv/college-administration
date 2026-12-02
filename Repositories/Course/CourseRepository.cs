
using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Data;
using CourseModel = CollegeAdministrationAPI.Models.Course;

namespace CollegeAdministrationAPI.Repositories.Course
{
    public class CourseRepository : ICourseRepository
    {
        private readonly CollegeDbContext _context;

        public CourseRepository(CollegeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CourseModel>> GetAllAsync()
        {
            return await _context.Courses.ToListAsync();
        }

        public async Task<CourseModel?> GetByIdAsync(int id)
        {
            return await _context.Courses.FindAsync(id);
        }

        public async Task<CourseModel> CreateAsync(CourseModel course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<bool> UpdateAsync(CourseModel course)
        {
            var existingCourse = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == course.CourseId);

            if (existingCourse == null)
            {
                return false;
            }

            existingCourse.CourseName = course.CourseName;
            existingCourse.CourseCode = course.CourseCode;
            existingCourse.Credits = course.Credits;
            existingCourse.DepartmentId = course.DepartmentId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
