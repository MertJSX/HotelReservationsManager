using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SystemForManagingHotel.Data;
using SystemForManagingHotel.Models;
using System;

namespace SystemForManagingHotel.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAuthenticated() => !string.IsNullOrEmpty(HttpContext.Session.GetString("username"));

        [HttpGet("reservations")]
        public async Task<IActionResult> Index(string search)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Резервации";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "reservations";
            ViewBag.SearchEgn = search;

            var query = _context.Reservations.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(r => 
                    EF.Functions.Like(r.CustomerEgn, $"{search}%") ||
                    EF.Functions.Like(r.Room, $"{search}%") ||
                    EF.Functions.Like(r.CheckinDate, $"{search}%") ||
                    EF.Functions.Like(r.ReleaseDate, $"{search}%") ||
                    EF.Functions.Like(r.Price, $"{search}%"));
            }

            var reservations = await query.ToListAsync();
            return View(reservations);
        }

        [HttpGet("reservations/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return RedirectToAction("Index");

            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Редактиране на резервация";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "reservations";

            return View(reservation);
        }

        [HttpGet("create-reservation")]
        public IActionResult Create()
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Нова резервация";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "reservations";

            return View();
        }

        [HttpPost("create-reservation")]
        public async Task<IActionResult> Create(Reservation reservation)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "reservations";

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Нова резервация";
                ViewBag.Style = "/public/menu.css";
                return View(reservation);
            }

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            ViewBag.Title = "Създадена резервация";
            ViewBag.SuccessTitle = "Резервацията е създадена";
            ViewBag.SuccessMessage = $"Резервация за клиент с ЕГН {reservation.CustomerEgn} е създадена успешно!";
            ViewBag.SuccessLink = "/create-reservation";
            ViewBag.SuccessLinkText = "Създай друга резервация";
            return View("Success");
        }

        public class ResCalcRequest {
            public string CustomerEgn { get; set; }
            public string RoomName { get; set; }
            public string CheckinDate { get; set; }
            public string ReleaseDate { get; set; }
        }

        [HttpPost("calculate-reservation-price")]
        public async Task<IActionResult> CalculatePrice([FromBody] ResCalcRequest req)
        {
            if (string.IsNullOrEmpty(req.CustomerEgn) || string.IsNullOrEmpty(req.RoomName) || 
                string.IsNullOrEmpty(req.CheckinDate) || string.IsNullOrEmpty(req.ReleaseDate))
            {
                return BadRequest(new { err = "Моля не оставяйте липсващи полета!" });
            }

            var customerData = await _context.Customers.FirstOrDefaultAsync(c => c.Egn == req.CustomerEgn);
            var roomData = await _context.Rooms.FirstOrDefaultAsync(r => r.Name == req.RoomName);

            if (customerData == null) return NotFound(new { err = "Клиентът не съществува!" });
            if (roomData == null) return NotFound(new { err = "Стаята не съществува!" });

            if (!DateTime.TryParse(req.CheckinDate, out var checkin) || 
                !DateTime.TryParse(req.ReleaseDate, out var release) || 
                checkin >= release)
            {
                return BadRequest(new { err = "Инвалидна дата!" });
            }

            // Client-side date evaluation for constraints
            var allReservations = await _context.Reservations.Where(r => r.Room == req.RoomName).ToListAsync();
            var overlap = allReservations.FirstOrDefault(r => {
                if(DateTime.TryParse(r.CheckinDate, out var cIn) && DateTime.TryParse(r.ReleaseDate, out var cOut)) {
                    bool condition1 = cIn >= checkin && cIn <= release;
                    bool condition2 = cOut >= checkin && cOut <= release;
                    bool condition3 = cIn <= checkin && cOut >= release;
                    return condition1 || condition2 || condition3;
                }
                return false;
            });

            if (overlap != null)
            {
                return BadRequest(new { err = $"Стаята е резервирана за {overlap.CheckinDate} - {overlap.ReleaseDate}. Моля сменете стаята или датите за резервация!" });
            }

            var days = (release - checkin).Days + 1;
            var price = days * (roomData.Price ?? 0);

            return Json(new { price });
        }

        [HttpPost("edit-reservation/{id}")]
        public async Task<IActionResult> Edit(int id, Reservation input)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "reservations";

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Редактиране на резервация";
                ViewBag.Style = "/public/menu.css";
                return View(input);
            }

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return RedirectToAction("Index");

            reservation.CustomerEgn = input.CustomerEgn;
            reservation.Room = input.Room;
            reservation.CheckinDate = input.CheckinDate;
            reservation.ReleaseDate = input.ReleaseDate;
            reservation.Price = input.Price;

            await _context.SaveChangesAsync();

            ViewBag.Title = "Запазено";
            ViewBag.SuccessTitle = "Промените са запазени";
            ViewBag.SuccessMessage = $"Промените са запазени успешно за резервацията на клиент с ЕГН {reservation.CustomerEgn}!";
            ViewBag.SuccessLink = "/reservations";
            ViewBag.SuccessLinkText = "Назад към резервации";
            return View("Success");
        }

        [HttpPost("delete-reservation/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "reservations";

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return RedirectToAction("Index");

            var cEgn = reservation.CustomerEgn;
            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();

            ViewBag.Title = "Резервации";
            ViewBag.SuccessTitle = "Успешно изтрита резервация";
            ViewBag.SuccessMessage = $"Резервацията за клиент с ЕГН {cEgn} е изтрита успешно!";
            ViewBag.SuccessLink = "/reservations";
            ViewBag.SuccessLinkText = "Назад към резервации";
            return View("Success");
        }
    }
}
