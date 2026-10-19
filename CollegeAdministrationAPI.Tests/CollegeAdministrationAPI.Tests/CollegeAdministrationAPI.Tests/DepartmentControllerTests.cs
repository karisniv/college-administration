using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using CollegeAdministrationAPI.Controllers;
using CollegeAdministrationAPI.Services.Department;
using CollegeAdministrationAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CollegeAdministrationAPI.Tests
{
    public class DepartmentControllerTests
    {
        [Fact]
        public async Task GetAllDepartments_ReturnsOkResult()
        {
            // Arrange
            var departments = new List<Department>
            {
                new Department
                {
                    DepartmentId = 1,
                    DepartmentName = "Information Technology",
                    Description = "IT Department"
                }
            };

            var service = new Mock<IDepartmentService>();
            service.Setup(s => s.GetAll())
                .ReturnsAsync((IEnumerable<Department>)departments);

            var logger = new Mock<ILogger<DepartmentController>>();
            var controller = new DepartmentController(
                service.Object, logger.Object);

            // Act
            var result = await controller.GetAllDepartments();

            // Assert
            Assert.IsType<OkObjectResult>(result.Result);
            service.Verify(s => s.GetAll(), Times.Once);
        }
    }
}