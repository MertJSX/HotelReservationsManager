using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Microsoft.Extensions.Configuration;
using SystemForManagingHotel.Data;

namespace SystemForManagingHotel.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet("login")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost("login")]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return RedirectToAction("Login");
            }

            var adminName = _configuration["HotelSettings:AdminName"];
            var adminPassword = _configuration["HotelSettings:AdminPassword"];

            if (username == adminName && password == adminPassword)
            {
                HttpContext.Session.SetString("username", username);
                HttpContext.Session.SetString("password", password);
                return RedirectToAction("Index", "Home");
            }

            var employee = _context.Employees
                .FirstOrDefault(e => e.Username == username && e.Password == password);

            if (employee != null)
            {
                HttpContext.Session.SetString("username", employee.Username);
                return RedirectToAction("Index", "Home");
            }

            return RedirectToAction("Login");
        }

        [HttpGet("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
