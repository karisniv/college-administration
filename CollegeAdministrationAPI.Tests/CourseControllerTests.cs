using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using CollegeAdministrationAPI.Controllers;
using CollegeAdministrationAPI.Services.Course;
using CollegeAdministrationAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CollegeAdministrationAPI.Tests
{
    public class CourseControllerTests
    {
        [Fact]
        public async Task GetAllCourses_ReturnsOkResult()
        {
            // Arrange
            var courses = new List<Course>
            {
                new Course
                {
                    CourseId = 1,
                    CourseName = "C# Programming",
                    CourseCode = "CS101",
                    Credits = 3,
                    DepartmentId = 1
                }
            };

            var service = new Mock<ICourseService>();
            service.Setup(s => s.GetAllAsync())
                .ReturnsAsync((IEnumerable<Course>)courses);

            var logger = new Mock<ILogger<CourseController>>();
            var controller = new CourseController(
                service.Object, logger.Object);

            // Act
            var result = await controller.GetAllCourses();

            // Assert
            Assert.IsType<OkObjectResult>(result.Result);
            service.Verify(s => s.GetAllAsync(), Times.Once);
        }
    }
}