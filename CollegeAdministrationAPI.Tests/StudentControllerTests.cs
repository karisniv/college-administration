using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using CollegeAdministrationAPI.Controllers;
using CollegeAdministrationAPI.Services.Student;
using CollegeAdministrationAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CollegeAdministrationAPI.Tests
{
    public class StudentControllerTests
    {
        [Fact]
        public async Task GetAllStudents_ReturnsOkResult()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student
                {
                    StudentId = 1,
                    StudentName = "Arun",
                    Email = "arun@example.com",
                    DepartmentId = 1
                }
            };

            var service = new Mock<IStudentService>();
            service.Setup(s => s.GetAll())
                .ReturnsAsync((IEnumerable<Student>)students);

            var logger = new Mock<ILogger<StudentController>>();
            var controller = new StudentController(
                service.Object, logger.Object);

            // Act
            var result = await controller.GetAllStudents();

            // Assert
            Assert.IsType<OkObjectResult>(result.Result);
            service.Verify(s => s.GetAll(), Times.Once);
        }
    }
}