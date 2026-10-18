
using CollegeAdministrationAPI.Queries.Course;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAdministrationAPI.Controllers.Queries
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CourseQueryController : ControllerBase
    {
        private readonly CourseEnrollmentQuery _query;

        public CourseQueryController(CourseEnrollmentQuery query)
        {
            _query = query;
        }

        [HttpGet("enrollment-count")]
        public async Task<IActionResult> GetCoursesByEnrollmentCount()
        {
            var result =
                await _query.GetCoursesByEnrollmentCountAsync();

            return Ok(result);
        }
    }
}
