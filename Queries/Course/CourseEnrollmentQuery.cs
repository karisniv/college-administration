
using CollegeAdministrationAPI.Data;
using CollegeAdministrationAPI.Models;

using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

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
        //    from c in Courses
        //    join e in Enrollments
        //        on c.CourseId equals e.CourseId into enrollmentGroup
        //    orderby enrollmentGroup.Count() descending
        //    select new
        //    {
        //        c.CourseId,
        //c.CourseName,
        //c.CourseCode,
        //EnrollmentCount = enrollmentGroup.Count()
        //}


        //    from c in Courses
        //    join e in Enrollments
        //        on c.CourseId equals e.CourseId
        //    select new
        //    {
        //        c.CourseId,
        //c.CourseName,
        //e.EnrollmentId,
        //e.StudentId
        //    }

//        SELECT
//    c.CourseId,
//    c.CourseName,
//    COUNT(e.EnrollmentId) AS EnrollmentCount
//FROM Courses c
//INNER JOIN Enrollments e
//    ON c.CourseId = e.CourseId
//GROUP BY
//    c.CourseId,
//    c.CourseName
//HAVING COUNT(e.EnrollmentId) > 1;
}
}
