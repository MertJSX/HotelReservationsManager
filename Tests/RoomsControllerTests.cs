using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SystemForManagingHotel.Controllers;
using SystemForManagingHotel.Models;
using Xunit;

namespace HotelReservationsManager.Tests
{
    public class RoomsControllerTests
    {
        [Fact]
        public async Task Create_InvalidModelState_ReturnsView()
        {
            // Arrange
            using var context = MockHelper.GetInMemoryDbContext();
            var controller = new RoomsController(context)
            {
                ControllerContext = MockHelper.GetControllerContextWithSession("admin")
            };
            controller.ModelState.AddModelError("Name", "Required");
            var newRoom = new Room();

            // Act
            var result = await controller.Create(newRoom);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(newRoom, viewResult.Model);
        }

        [Fact]
        public async Task Create_ValidRoom_SavesToDatabaseAndReturnsSuccess()
        {
            // Arrange
            using var context = MockHelper.GetInMemoryDbContext();
            var controller = new RoomsController(context)
            {
                ControllerContext = MockHelper.GetControllerContextWithSession("admin")
            };
            var newRoom = new Room { Name = "101", Capacity = 2, Price = 100 };

            // Act
            var result = await controller.Create(newRoom);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("Success", viewResult.ViewName);
            var savedRoom = await context.Rooms.FindAsync(newRoom.Id);
            Assert.NotNull(savedRoom);
            Assert.Equal("101", savedRoom.Name);
            Assert.True(savedRoom.Free);
        }

        [Fact]
        public async Task SearchRooms_ReturnsJsonWithAvailableRooms()
        {
            // Arrange
            using var context = MockHelper.GetInMemoryDbContext();
            context.Rooms.Add(new Room { Name = "Deluxe 101", Capacity = 2, Price = 150 });
            context.Rooms.Add(new Room { Name = "Standard 202", Capacity = 1, Price = 100 });
            await context.SaveChangesAsync();

            var controller = new RoomsController(context)
            {
                ControllerContext = MockHelper.GetControllerContextWithSession("admin")
            };

            // Act
            var result = await controller.SearchRooms("Deluxe") as JsonResult;

            // Assert
            Assert.NotNull(result);
            var jsonString = System.Text.Json.JsonSerializer.Serialize(result.Value);
            Assert.Contains("Deluxe 101", jsonString);
            Assert.DoesNotContain("Standard 202", jsonString);
        }
    }
}
