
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
                from s in _context.Students
                join d in _context.Departments
                    on s.DepartmentId equals d.DepartmentId
                select new
                {
                    s.StudentId,
                    s.StudentName,
                    d.DepartmentName
                }
            ).ToListAsync();

            return result;
        }

    }
}
