using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SystemForManagingHotel.Controllers;
using SystemForManagingHotel.Models;
using Xunit;

namespace HotelReservationsManager.Tests
{
    public class ReservationsControllerTests
    {
        [Fact]
        public async Task CalculatePrice_MissingFields_ReturnsBadRequest()
        {
            // Arrange
            using var context = MockHelper.GetInMemoryDbContext();
            var controller = new ReservationsController(context)
            {
                ControllerContext = MockHelper.GetControllerContextWithSession("admin")
            };

            var req = new ReservationsController.ResCalcRequest
            {
                CustomerEgn = "", // Missing
                RoomName = "101",
                CheckinDate = "2024-01-01",
                ReleaseDate = "2024-01-05"
            };

            // Act
            var result = await controller.CalculatePrice(req);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Моля не оставяйте липсващи полета!", badRequest.Value.ToString());
        }

        [Fact]
        public async Task CalculatePrice_ValidData_ReturnsCorrectPrice()
        {
            // Arrange
            using var context = MockHelper.GetInMemoryDbContext();
            context.Rooms.Add(new Room { Name = "101", Capacity = 2, Price = 100 });
            context.Customers.Add(new Customer { Egn = "1234567890", Realname = "Test", Email = "t@t.com" });
            await context.SaveChangesAsync();

            var controller = new ReservationsController(context)
            {
                ControllerContext = MockHelper.GetControllerContextWithSession("admin")
            };

            var req = new ReservationsController.ResCalcRequest
            {
                CustomerEgn = "1234567890",
                RoomName = "101",
                CheckinDate = "2024-01-01",
                ReleaseDate = "2024-01-05" // 5 days total: 1st, 2nd, 3rd, 4th, 5th -> 5 * 100 = 500
            };

            // Act
            var result = await controller.CalculatePrice(req) as JsonResult;

            // Assert
            Assert.NotNull(result);
            Assert.Contains("500", result.Value.ToString());
        }

        [Fact]
        public async Task CalculatePrice_RoomAlreadyBooked_ReturnsBadRequestWithOverlapError()
        {
            // Arrange
            using var context = MockHelper.GetInMemoryDbContext();
            context.Rooms.Add(new Room { Name = "101", Capacity = 2, Price = 100 });
            context.Customers.Add(new Customer { Egn = "1234567890", Realname = "Test", Email = "t@t.com" });
            context.Reservations.Add(new Reservation 
            { 
                Room = "101", 
                CustomerEgn = "111", 
                CheckinDate = "2024-01-02", 
                ReleaseDate = "2024-01-10",
                Price = "900"
            });
            await context.SaveChangesAsync();

            var controller = new ReservationsController(context)
            {
                ControllerContext = MockHelper.GetControllerContextWithSession("admin")
            };

            var req = new ReservationsController.ResCalcRequest
            {
                CustomerEgn = "1234567890",
                RoomName = "101",
                CheckinDate = "2024-01-01",
                ReleaseDate = "2024-01-05" // Overlaps with 02-10
            };

            // Act
            var result = await controller.CalculatePrice(req);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Стаята е резервирана", badRequest.Value.ToString());
        }
    }
}
