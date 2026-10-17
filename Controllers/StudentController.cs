
using CollegeAdministrationAPI.DTO.Student;
using StudentModel = CollegeAdministrationAPI.Models.Student;
using CollegeAdministrationAPI.Services.Student;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAdministrationAPI.Controllers
{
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
    }
}
