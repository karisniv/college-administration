
using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Data;

namespace CollegeAdministrationAPI.Queries.Course
{
    public class CourseEnrollmentQuery
    {
        private readonly CollegeDbContext _context;

        public CourseEnrollmentQuery(CollegeDbContext context)
        {
            _context = context;
        }

        public async Task<object> GetCoursesByEnrollmentCountAsync()
        {
            var result = await _context.Courses
                .GroupJoin(
                    _context.Enrollments,
                    course => course.CourseId,
                    enrollment => enrollment.CourseId,
                    (course, enrollments) => new
                    {
                        course.CourseId,
                        course.CourseName,
                        course.CourseCode,
                        EnrollmentCount = enrollments.Count()
                    })
                .OrderByDescending(course => course.EnrollmentCount)
                .ToListAsync();

            return result;
        }
    }
}
