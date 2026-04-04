using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SystemForManagingHotel.Controllers;
using SystemForManagingHotel.Models;
using Xunit;

namespace HotelReservationsManager.Tests
{
    public class CustomersControllerTests
    {
        [Fact]
        public async Task Create_InvalidModelState_ReturnsView()
        {
            // Arrange
            using var context = MockHelper.GetInMemoryDbContext();
            var controller = new CustomersController(context)
            {
                ControllerContext = MockHelper.GetControllerContextWithSession("admin")
            };
            controller.ModelState.AddModelError("Egn", "Required");
            var newCustomer = new Customer();

            // Act
            var result = await controller.Create(newCustomer);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(newCustomer, viewResult.Model);
        }

        [Fact]
        public async Task SearchCustomers_FiltersCorrectlyAndReturnsJson()
        {
            // Arrange
            using var context = MockHelper.GetInMemoryDbContext();
            context.Customers.Add(new Customer { Egn = "1111111111", Realname = "Ivan Ivanov", Email = "ivan@test.com" });
            context.Customers.Add(new Customer { Egn = "2222222222", Realname = "Georgi Georgiev", Email = "georgi@test.com" });
            await context.SaveChangesAsync();

            var controller = new CustomersController(context)
            {
                ControllerContext = MockHelper.GetControllerContextWithSession("admin")
            };

            // Act
            var result = await controller.SearchCustomers("Ivan") as JsonResult;

            // Assert
            Assert.NotNull(result);
            var jsonString = System.Text.Json.JsonSerializer.Serialize(result.Value);
            Assert.Contains("1111111111", jsonString);
            Assert.Contains("Ivan Ivanov", jsonString);
            Assert.DoesNotContain("2222222222", jsonString);
        }
    }
}
