
using CollegeAdministrationAPI.Data;
using CollegeAdministrationAPI.Models;
using Microsoft.EntityFrameworkCore;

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
        //        from d in Departments
        //select new
        //{
        //    DepartmentId = d.DepartmentId,
        //    DepartmentName = d.DepartmentName,
        //    StudentCount = Students.Count(
        //        s => s.DepartmentId == d.DepartmentId
        //    )
        //}


//        from d in Departments
//orderby Students.Count(s => s.DepartmentId == d.DepartmentId) descending
//select new
//{
//    d.DepartmentName,
//    StudentCount = Students.Count(
//        s => s.DepartmentId == d.DepartmentId)
//}
    }
}
