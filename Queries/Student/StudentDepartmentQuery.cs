
using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Data;

namespace CollegeAdministrationAPI.Queries.Student
{
    public class StudentDepartmentQuery
    {
        private readonly CollegeDbContext _context;

        public StudentDepartmentQuery(CollegeDbContext context)
        {
            _context = context;
        }

        public async Task<object> GetStudentsWithDepartmentsAsync()
        {
            var result = await (
                from student in _context.Students
                join department in _context.Departments
                    on student.DepartmentId equals department.DepartmentId
                select new
                {
                    student.StudentId,
                    student.StudentName,
                    student.Email,
                    DepartmentName = department.DepartmentName
                }
            ).ToListAsync();

            return result;
        }
    }
}
