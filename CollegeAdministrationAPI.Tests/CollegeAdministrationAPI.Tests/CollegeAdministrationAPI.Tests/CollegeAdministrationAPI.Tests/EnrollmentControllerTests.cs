using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using CollegeAdministrationAPI.Controllers;
using CollegeAdministrationAPI.Services.Enrollment;
using CollegeAdministrationAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CollegeAdministrationAPI.Tests
{
    public class EnrollmentControllerTests
    {
        [Fact]
        public async Task GetAllEnrollments_ReturnsOkResult()
        {
            // Arrange
            var enrollments = new List<Enrollment>
            {
                new Enrollment
                {
                    EnrollmentId = 1,
                    StudentId = 1,
                    CourseId = 1,
                    Status = "Active"
                }
            };

            var service = new Mock<IEnrollmentService>();
            service.Setup(s => s.GetAllAsync())
                .ReturnsAsync((IEnumerable<Enrollment>)enrollments);

            var logger = new Mock<ILogger<EnrollmentController>>();
            var controller = new EnrollmentController(
                service.Object, logger.Object);

            // Act
            var result = await controller.GetAllEnrollments();

            // Assert
            Assert.IsType<OkObjectResult>(result.Result);
            service.Verify(s => s.GetAllAsync(), Times.Once);
        }
    }
}