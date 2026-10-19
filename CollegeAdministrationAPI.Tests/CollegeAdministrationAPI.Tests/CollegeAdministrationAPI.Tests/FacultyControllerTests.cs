using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using CollegeAdministrationAPI.Controllers;
using CollegeAdministrationAPI.Services.Faculty;
using CollegeAdministrationAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CollegeAdministrationAPI.Tests
{
    public class FacultyControllerTests
    {
        [Fact]
        public async Task GetAllFaculty_ReturnsOkResult()
        {
            // Arrange
            var faculty = new List<Faculty>
            {
                new Faculty
                {
                    FacultyId = 1,
                    FacultyName = "Priya",
                    Email = "priya@example.com",
                    Designation = "Assistant Professor",
                    DepartmentId = 1
                }
            };

            var service = new Mock<IFacultyService>();
            service.Setup(s => s.GetAll())
                .ReturnsAsync((IEnumerable<Faculty>)faculty);

            var logger = new Mock<ILogger<FacultyController>>();
            var controller = new FacultyController(
                service.Object, logger.Object);

            // Act
            var result = await controller.GetAllFaculty();

            // Assert
            Assert.IsType<OkObjectResult>(result.Result);
            service.Verify(s => s.GetAll(), Times.Once);
        }
    }
}