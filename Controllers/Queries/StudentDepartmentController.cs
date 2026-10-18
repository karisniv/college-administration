
using Microsoft.AspNetCore.Mvc;
using CollegeAdministrationAPI.Queries.Student;

namespace CollegeAdministrationAPI.Controllers.Queries
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentDepartmentController : ControllerBase
    {
        private readonly StudentDepartmentQuery _query;

        public StudentDepartmentController(StudentDepartmentQuery query)
        {
            _query = query;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudentsWithDepartments()
        {
            var result = await _query.GetStudentsWithDepartmentsAsync();
            return Ok(result);
        }
    }
}
