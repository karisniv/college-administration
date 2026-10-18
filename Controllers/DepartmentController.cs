
using CollegeAdministrationAPI.DTO.Department;
using CollegeAdministrationAPI.Models;
using CollegeAdministrationAPI.Services.Department;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAdministrationAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService departmentService;
        private readonly ILogger<DepartmentController> logger;

        public DepartmentController(
            IDepartmentService _departmentService,
            ILogger<DepartmentController> _logger)
        {
            departmentService = _departmentService;
            logger = _logger;
        }

        // GET: api/Department/GetAllDepartments
        [HttpGet("GetAllDepartments")]
        public async Task<ActionResult<IEnumerable<DepartmentResponseDTO>>> GetAllDepartments()
        {
            logger.LogInformation("GetAllDepartments endpoint called");

            var departments = await departmentService.GetAll();

            var departmentDTOs = departments.Select(department =>
                new DepartmentResponseDTO
                {
                    DepartmentId = department.DepartmentId,
                    DepartmentName = department.DepartmentName,
                    Description = department.Description
                });

            logger.LogInformation(
                "Retrieved {DepartmentCount} departments",
                departmentDTOs.Count());

            return Ok(departmentDTOs);
        }

        // GET: api/Department/GetDepartmentById/1
        [HttpGet("GetDepartmentById/{id:int}")]
        public async Task<ActionResult<DepartmentResponseDTO>> GetDepartmentById(int id)
        {
            logger.LogInformation(
                "Retrieving department with ID: {DepartmentId}", id);

            var department = await departmentService.GetById(id);

            if (department == null)
            {
                logger.LogWarning(
                    "Department with ID {DepartmentId} not found", id);

                return NotFound("Department not found");
            }

            var departmentDTO = new DepartmentResponseDTO
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                Description = department.Description
            };

            return Ok(departmentDTO);
        }

        // POST: api/Department/CreateDepartment
        [HttpPost("CreateDepartment")]
        public async Task<ActionResult<DepartmentResponseDTO>> CreateDepartment(
            [FromBody] DepartmentRequestDTO departmentDTO)
        {
            logger.LogInformation(
                "Creating department: {DepartmentName}",
                departmentDTO.DepartmentName);

            var department = new Department
            {
                DepartmentName = departmentDTO.DepartmentName,
                Description = departmentDTO.Description
            };

            var createdDepartment = await departmentService.Create(department);

            var responseDTO = new DepartmentResponseDTO
            {
                DepartmentId = createdDepartment.DepartmentId,
                DepartmentName = createdDepartment.DepartmentName,
                Description = createdDepartment.Description
            };

            logger.LogInformation(
                "Department created successfully with ID {DepartmentId}",
                responseDTO.DepartmentId);

            return CreatedAtAction(
                nameof(GetDepartmentById),
                new { id = responseDTO.DepartmentId },
                responseDTO);
        }
        //update

        // PUT: api/Department/UpdateDepartment/1
        [HttpPut("UpdateDepartment/{id:int}")]
        public async Task<IActionResult> UpdateDepartment(
            int id,
            [FromBody] DepartmentRequestDTO departmentDTO)
        {
            logger.LogInformation(
                "Updating department with ID: {DepartmentId}", id);

            var department = new Department
            {
                DepartmentId = id,
                DepartmentName = departmentDTO.DepartmentName,
                Description = departmentDTO.Description
            };

            var updated = await departmentService.Update(id, department);

            if (!updated)
            {
                logger.LogWarning(
                    "Department with ID {DepartmentId} not found", id);

                return NotFound("Department not found");
            }

            logger.LogInformation(
                "Department with ID {DepartmentId} updated successfully", id);

            return Ok("Department updated successfully");
        }

        //delete

        // DELETE: api/Department/DeleteDepartment/1
        [HttpDelete("DeleteDepartment/{id:int}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            logger.LogInformation(
                "Deleting department with ID: {DepartmentId}", id);

            var deleted = await departmentService.Delete(id);

            if (!deleted)
            {
                logger.LogWarning(
                    "Department with ID {DepartmentId} not found", id);

                return NotFound("Department not found");
            }

            logger.LogInformation(
                "Department with ID {DepartmentId} deleted successfully", id);

            return NoContent();
        }



    }
}
