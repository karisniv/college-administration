
using CollegeAdministrationAPI.DTO.Course;
using CollegeAdministrationAPI.Services.Course;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CourseModel = CollegeAdministrationAPI.Models.Course;

namespace CollegeAdministrationAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly ILogger<CourseController> _logger;

        public CourseController(
            ICourseService courseService,
            ILogger<CourseController> logger)
        {
            _courseService = courseService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseResponseDTO>>> GetAllCourses()
        {
            _logger.LogInformation("Fetching all courses");

            var courses = await _courseService.GetAllAsync();

            var response = courses.Select(c => new CourseResponseDTO
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
             CourseCode = c.CourseCode,
                Credits = c.Credits,
                DepartmentId = c.DepartmentId
            });

            return Ok(response);
        }
        //[AllowAnonymous]--remove authorization
        [HttpGet("{id:int}")]
        
        public async Task<ActionResult<CourseResponseDTO>> GetCourseById(int id)
        {
            var course = await _courseService.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            return Ok(new CourseResponseDTO
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
             CourseCode = course.CourseCode,
                Credits = course.Credits,
                DepartmentId = course.DepartmentId
            });
        }

        [HttpPost]
        public async Task<ActionResult<CourseResponseDTO>> CreateCourse(
            CourseRequestDTO request)
        {
            var course = new CourseModel
            {
               CourseName = request.CourseName,
                CourseCode = request.CourseCode,
                Credits = request.Credits,
                DepartmentId = request.DepartmentId
            };

            var created = await _courseService.CreateAsync(course);

            var response = new CourseResponseDTO
            {
                CourseId = created.CourseId,
                CourseName = created.CourseName,
              CourseCode = created.CourseCode,
                Credits = created.Credits,
                DepartmentId = created.DepartmentId
            };

            return CreatedAtAction(
                nameof(GetCourseById),
                new { id = created.CourseId },
                response);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCourse(
            int id, CourseRequestDTO request)
        {
            var existing = await _courseService.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

           existing.CourseName = request.CourseName;
            existing.CourseCode = request.CourseCode;
            existing.Credits = request.Credits;
            existing.DepartmentId = request.DepartmentId;

            var updated = await _courseService.UpdateAsync(existing);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var deleted = await _courseService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
