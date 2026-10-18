
using Microsoft.AspNetCore.Mvc;
using CollegeAdministrationAPI.Queries.Department;

namespace CollegeAdministrationAPI.Controllers.Queries
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentQueryController : ControllerBase
    {
        private readonly DepartmentStudentCountQuery _query;

        public DepartmentQueryController(
            DepartmentStudentCountQuery query)
        {
            _query = query;
        }

        [HttpGet("student-count")]
        public async Task<IActionResult> GetStudentCountByDepartment()
        {
            var result = await _query.GetStudentCountByDepartmentAsync();
            return Ok(result);
        }
    }
}
