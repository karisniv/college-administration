
using Microsoft.EntityFrameworkCore;
using CollegeAdministrationAPI.Data;

namespace CollegeAdministrationAPI.Queries.Department

{
    public class DepartmentStudentCountQuery
    {
        private readonly CollegeDbContext _context;

        public DepartmentStudentCountQuery(CollegeDbContext context)
        {
            _context = context;
        }

        public async Task<object> GetStudentCountByDepartmentAsync()
        {
            var result = await _context.Departments
                .Select(department => new
                {
                    DepartmentId = department.DepartmentId,
                    DepartmentName = department.DepartmentName,
                    StudentCount = _context.Students
                        .Count(student =>
                            student.DepartmentId == department.DepartmentId)
                })
                .ToListAsync();

            return result;
        }
    }
}
