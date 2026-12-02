
using CollegeAdministrationAPI.DTO.Enrollment;
using CollegeAdministrationAPI.Services.Enrollment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EnrollmentModel = CollegeAdministrationAPI.Models.Enrollment;

namespace CollegeAdministrationAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly ILogger<EnrollmentController> _logger;

        public EnrollmentController(
            IEnrollmentService enrollmentService,
            ILogger<EnrollmentController> logger)
        {
            _enrollmentService = enrollmentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EnrollmentResponseDTO>>>
            GetAllEnrollments()
        {
            _logger.LogInformation("Fetching all enrollments");

            var enrollments = await _enrollmentService.GetAllAsync();

            var response = enrollments.Select(e => new EnrollmentResponseDTO
            {
                // EnrollmentId = e.EnrollmentId,
                //StudentId = e.StudentId,
                StudentName = e.Student?.StudentName ?? "Unknown",
                CourseId = e.CourseId,
                EnrollmentDate = e.EnrollmentDate,
                Status = e.Status
            });

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EnrollmentResponseDTO>>
            GetEnrollmentById(int id)
        {
            var enrollment = await _enrollmentService.GetByIdAsync(id);

            if (enrollment == null)
                return NotFound();

            var response = new EnrollmentResponseDTO
            {
                //  EnrollmentId = enrollment.EnrollmentId,
                //StudentId = enrollment.StudentId,
                StudentName = enrollment.Student?.StudentName ?? "Unknown",
                CourseId = enrollment.CourseId,
                EnrollmentDate = enrollment.EnrollmentDate,
                Status = enrollment.Status
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<EnrollmentResponseDTO>>
            CreateEnrollment(EnrollmentRequestDTO request)
        {
            var enrollment = new EnrollmentModel
            {
                StudentId = request.StudentId,
               
                CourseId = request.CourseId,
                EnrollmentDate = request.EnrollmentDate,
                Status = request.Status
            };

            var created = await _enrollmentService.CreateAsync(enrollment);

            var response = new EnrollmentResponseDTO
            {
                // EnrollmentId = created.EnrollmentId,
                // StudentId = created.StudentId,
                StudentName = created.Student?.StudentName ?? "Unknown",
                CourseId = created.CourseId,
                EnrollmentDate = created.EnrollmentDate,
                Status = created.Status
            };

            return CreatedAtAction(
                nameof(GetEnrollmentById),
                new { id = created.EnrollmentId },
                response);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEnrollment(
            int id, EnrollmentRequestDTO request)
        {
            var existing = await _enrollmentService.GetByIdAsync(id);

            if (existing == null)
                return NotFound();
           
            existing.StudentId = request.StudentId;
            existing.CourseId = request.CourseId;
            existing.EnrollmentDate = request.EnrollmentDate;
            existing.Status = request.Status;

            var updated = await _enrollmentService.UpdateAsync(existing);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var deleted = await _enrollmentService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
