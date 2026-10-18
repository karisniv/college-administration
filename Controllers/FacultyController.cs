
using CollegeAdministrationAPI.DTO.Faculty;
using CollegeAdministrationAPI.Services.Faculty;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FacultyModel = CollegeAdministrationAPI.Models.Faculty;

namespace CollegeAdministrationAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FacultyController : ControllerBase
    {
        private readonly IFacultyService facultyService;
        private readonly ILogger<FacultyController> logger;

        public FacultyController(
            IFacultyService _facultyService,
            ILogger<FacultyController> _logger)
        {
            facultyService = _facultyService;
            logger = _logger;
        }

        [HttpGet("GetAllFaculty")]
        public async Task<ActionResult<IEnumerable<FacultyResponseDTO>>> GetAllFaculty()
        {
            var facultyList = await facultyService.GetAll();

            var response = facultyList.Select(f => new FacultyResponseDTO
            {
                FacultyId = f.FacultyId,
                FacultyName = f.FacultyName,
                Email = f.Email,
                Designation = f.Designation,
                DepartmentId = f.DepartmentId
            });

            logger.LogInformation("Retrieved faculty records");

            return Ok(response);
        }

        [HttpGet("GetFacultyById/{id:int}")]
        public async Task<ActionResult<FacultyResponseDTO>> GetFacultyById(int id)
        {
            var faculty = await facultyService.GetById(id);

            if (faculty == null)
            {
                return NotFound("Faculty not found");
            }

            var response = new FacultyResponseDTO
            {
                FacultyId = faculty.FacultyId,
                FacultyName = faculty.FacultyName,
                Email = faculty.Email,
                Designation = faculty.Designation,
                DepartmentId = faculty.DepartmentId
            };

            return Ok(response);
        }

        [HttpPost("CreateFaculty")]
        public async Task<ActionResult<FacultyResponseDTO>> CreateFaculty(
            FacultyRequestDTO request)
        {
            var faculty = new FacultyModel
            {
                FacultyName = request.FacultyName,
                Email = request.Email,
                Designation = request.Designation,
                DepartmentId = request.DepartmentId
            };

            var created = await facultyService.Create(faculty);

            var response = new FacultyResponseDTO
            {
                FacultyId = created.FacultyId,
                FacultyName = created.FacultyName,
                Email = created.Email,
                Designation = created.Designation,
                DepartmentId = created.DepartmentId
            };

            return CreatedAtAction(
                nameof(GetFacultyById),
                new { id = created.FacultyId },
                response);
        }

        [HttpPut("UpdateFaculty/{id:int}")]
        public async Task<IActionResult> UpdateFaculty(
            int id, FacultyRequestDTO request)
        {
            var faculty = new FacultyModel
            {
                FacultyName = request.FacultyName,
                Email = request.Email,
                Designation = request.Designation,
                DepartmentId = request.DepartmentId
            };

            var updated = await facultyService.Update(id, faculty);

            if (!updated)
            {
                return NotFound("Faculty not found");
            }

            return NoContent();
        }

        [HttpDelete("DeleteFaculty/{id:int}")]
        public async Task<IActionResult> DeleteFaculty(int id)
        {
            var deleted = await facultyService.Delete(id);

            if (!deleted)
            {
                return NotFound("Faculty not found");
            }

            return NoContent();
        }
    }
}
