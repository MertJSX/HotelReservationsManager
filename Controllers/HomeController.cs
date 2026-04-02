using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SystemForManagingHotel.Data;

namespace SystemForManagingHotel.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public HomeController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet("home")]
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var username = HttpContext.Session.GetString("username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Auth");
            }

            var currentMonth = DateTime.Now.Month.ToString("D2");

            var employeeCount = await _context.Employees.CountAsync();
            var customerCount = await _context.Customers.CountAsync();
            
            var reservations = await _context.Reservations.ToListAsync();
            var monthlyReservationsCount = reservations.Count(r => 
                !string.IsNullOrEmpty(r.CheckinDate) && 
                r.CheckinDate.Length >= 7 && 
                r.CheckinDate.Substring(5, 2) == currentMonth);
                
            var totalProfit = reservations
                .Where(r => !string.IsNullOrEmpty(r.CheckinDate) && r.CheckinDate.Length >= 7 && r.CheckinDate.Substring(5, 2) == currentMonth)
                .Sum(r => double.TryParse(r.Price, out var p) ? p : 0);

            var occupiedRooms = await _context.Rooms.CountAsync(r => r.Free == false);
            var totalRooms = await _context.Rooms.CountAsync();

            Models.Employee userData = null;
            if (username != _configuration["HotelSettings:AdminName"])
            {
                userData = await _context.Employees.FirstOrDefaultAsync(e => e.Username == username);
            }

            ViewBag.Title = "Статистики";
            ViewBag.Username = username;
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "home";

            ViewBag.Stats = new {
                EmployeeCount = employeeCount,
                CustomerCount = customerCount,
                TotalProfit = totalProfit,
                OccupiedRooms = occupiedRooms,
                TotalRooms = totalRooms,
                MonthlyReservations = monthlyReservationsCount
            };
            ViewBag.UserData = userData;

            return View();
        }
    }
}
