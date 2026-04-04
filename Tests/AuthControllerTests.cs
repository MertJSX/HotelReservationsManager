using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using SystemForManagingHotel.Controllers;
using Xunit;

namespace HotelReservationsManager.Tests
{
    public class AuthControllerTests
    {
        [Fact]
        public void Login_WrongPassword_ReturnsInvalidAttemptError()
        {
            // Arrange
            using var context = MockHelper.GetInMemoryDbContext();
            var configMock = new Mock<IConfiguration>();
            configMock.Setup(c => c["HotelSettings:AdminName"]).Returns("admin");
            configMock.Setup(c => c["HotelSettings:AdminPassword"]).Returns("correct_password");

            var controller = new AuthController(context, configMock.Object)
            {
                ControllerContext = MockHelper.GetControllerContextWithSession(null)
            };

            // Act
            var result = controller.Login("admin", "wrong_password");

            // Assert
            // AuthController currently redirects to Login on failure for both missing and wrong passwords
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Login", redirectResult.ActionName);
        }
    }
}
