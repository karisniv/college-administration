
using CollegeAdministrationAPI.DTO.Student;
using CollegeAdministrationAPI.Services.Student;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudentModel = CollegeAdministrationAPI.Models.Student;

namespace CollegeAdministrationAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService studentService;
        private readonly ILogger<StudentController> logger;

        public StudentController(
            IStudentService _studentService,
            ILogger<StudentController> _logger)
        {
            studentService = _studentService;
            logger = _logger;
        }

        // GET: api/Student/GetAllStudents
        [HttpGet("GetAllStudents")]
        public async Task<ActionResult<IEnumerable<StudentResponseDTO>>> GetAllStudents()
        {
            logger.LogInformation("GetAllStudents endpoint called");

            var students = await studentService.GetAll();

            var studentDTOs = students.Select(student =>
                new StudentResponseDTO
                {
                    StudentId = student.StudentId,
                    StudentName = student.StudentName,
                    Email = student.Email,
                    DateOfBirth = student.DateOfBirth,
                    DepartmentId = student.DepartmentId
                });

            logger.LogInformation(
                "Retrieved {StudentCount} students",
                studentDTOs.Count());

            return Ok(studentDTOs);
        }

        // GET: api/Student/GetStudentById/1
        [HttpGet("GetStudentById/{id:int}")]
        public async Task<ActionResult<StudentResponseDTO>> GetStudentById(int id)
        {
            logger.LogInformation(
                "Retrieving student with ID: {StudentId}", id);

            StudentModel? student = await studentService.GetById(id);

            if (student == null)
            {
                logger.LogWarning(
                    "Student with ID {StudentId} not found", id);

                return NotFound("Student not found");
            }

            var studentDTO = new StudentResponseDTO
            {
                StudentId = student.StudentId,
                StudentName = student.StudentName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth,
                DepartmentId = student.DepartmentId
            };

            return Ok(studentDTO);
        }


        [HttpPost("CreateStudent")]
        public async Task<ActionResult<StudentResponseDTO>> CreateStudent(
            StudentRequestDTO studentRequest)
        {
            var student = new CollegeAdministrationAPI.Models.Student
            {
                StudentName = studentRequest.StudentName,
                Email = studentRequest.Email,
                DateOfBirth = studentRequest.DateOfBirth,
                DepartmentId = studentRequest.DepartmentId
            };

            var createdStudent = await studentService.Create(student);

            var responseDTO = new StudentResponseDTO
            {
                StudentId = createdStudent.StudentId,
                StudentName = createdStudent.StudentName,
                Email = createdStudent.Email,
                DateOfBirth = createdStudent.DateOfBirth,
                DepartmentId = createdStudent.DepartmentId
            };

            logger.LogInformation(
                "Created student with ID: {StudentId}",
                createdStudent.StudentId);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = createdStudent.StudentId },
                responseDTO);
        }


        [HttpPut("UpdateStudent/{id:int}")]
        public async Task<IActionResult> UpdateStudent(
            int id, StudentRequestDTO studentRequest)
        {
            var student = new CollegeAdministrationAPI.Models.Student
            {
                StudentName = studentRequest.StudentName,
                Email = studentRequest.Email,
                DateOfBirth = studentRequest.DateOfBirth,
                DepartmentId = studentRequest.DepartmentId
            };

            var updated = await studentService.Update(id, student);

            if (!updated)
            {
                logger.LogWarning(
                    "Student with ID {StudentId} not found for update", id);

                return NotFound("Student not found");
            }

            logger.LogInformation("Updated student with ID: {StudentId}", id);

            return NoContent();
        }


        [HttpDelete("DeleteStudent/{id:int}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var deleted = await studentService.Delete(id);

            if (!deleted)
            {
                logger.LogWarning(
                    "Student with ID {StudentId} not found for deletion", id);

                return NotFound("Student not found");
            }

            logger.LogInformation("Deleted student with ID: {StudentId}", id);

            return NoContent();
        }


    }
}
