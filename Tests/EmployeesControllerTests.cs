using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using SystemForManagingHotel.Controllers;
using SystemForManagingHotel.Models;
using Xunit;

namespace HotelReservationsManager.Tests
{
    public class EmployeesControllerTests
    {
        [Fact]
        public async Task Create_ValidEmployee_SavesToDatabase()
        {
            // Arrange
            using var context = MockHelper.GetInMemoryDbContext();
            var configMock = new Mock<IConfiguration>();
            configMock.Setup(c => c["HotelSettings:AdminName"]).Returns("admin");

            var controller = new EmployeesController(context, configMock.Object)
            {
                ControllerContext = MockHelper.GetControllerContextWithSession("admin")
            };

            var newEmployee = new Employee
            {
                Username = "new_emp",
                Password = "pwd",
                Realname = "Ivan Ivanov",
                Egn = "1234567890",
                Email = "test@example.com"
            };

            // Act
            var result = await controller.Create(newEmployee);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("~/Views/Shared/Success.cshtml", viewResult.ViewName);
            var saved = await context.Employees.FindAsync(newEmployee.Id);
            Assert.NotNull(saved);
            Assert.Equal("new_emp", saved.Username);
        }
    }
}
