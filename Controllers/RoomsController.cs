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
    public class RoomsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAuthenticated() => !string.IsNullOrEmpty(HttpContext.Session.GetString("username"));

        [HttpGet("rooms")]
        public async Task<IActionResult> Index(string search)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Стаи";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "rooms";
            ViewBag.SearchName = search;

            var query = _context.Rooms.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                // Note: capacity and price are double/int, SQLite LIKE on numeric might require CAST,
                // but for simplicity we rely on EF Core translation or filter in memory if it throws
                query = query.Where(r => 
                    EF.Functions.Like(r.Name, $"{search}%") ||
                    // Capacity and Price search mimicking the JS logic
                    EF.Functions.Like(r.Capacity.ToString(), $"{search}%") ||
                    EF.Functions.Like(r.Price.ToString(), $"{search}%"));
            }

            var rooms = await query.ToListAsync();
            return View(rooms);
        }

        [HttpGet("api/rooms/search")]
        public async Task<IActionResult> SearchRooms(string query)
        {
            if (!IsAuthenticated()) return Unauthorized();

            var q = _context.Rooms.AsQueryable();
            if (!string.IsNullOrEmpty(query))
            {
                q = q.Where(r => EF.Functions.Like(r.Name, $"%{query}%"));
            }
            
            var result = await q.Select(r => new { name = r.Name }).Take(20).ToListAsync();
            return Json(result);
        }

        [HttpGet("rooms/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return RedirectToAction("Index");

            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Rooms";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "rooms";

            return View(room);
        }

        [HttpGet("create-room")]
        public IActionResult Create()
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Нова стая";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "rooms";

            return View();
        }

        [HttpPost("create-room")]
        public async Task<IActionResult> Create(Room room)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "rooms";

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Нова стая";
                ViewBag.Style = "/public/menu.css";
                return View(room);
            }

            var existing = await _context.Rooms.FirstOrDefaultAsync(r => r.Name == room.Name);
            if (existing != null)
            {
                ViewBag.Title = "Грешка";
                ViewBag.ErrorTitle = "Грешка при създаване на стая";
                ViewBag.ErrorMessage = $"Стая с име {room.Name} вече съществува!";
                ViewBag.ErrorLink = "/create-room";
                ViewBag.ErrorLinkText = "Опитайте отново";
                return View("Error");
            }

            // Defaults
            room.Free = true;
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            ViewBag.Title = "Създадена стая";
            ViewBag.SuccessTitle = "Стаята е създадена";
            ViewBag.SuccessMessage = $"Стая с име {room.Name} и капацитет {room.Capacity} е създадена успешно!";
            ViewBag.SuccessLink = "/create-room";
            ViewBag.SuccessLinkText = "Създай друга стая";
            return View("Success");
        }

        [HttpPost("edit-room/{id}")]
        public async Task<IActionResult> Edit(int id, Room input, string free)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "rooms";

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Rooms";
                ViewBag.Style = "/public/menu.css";
                return View(input);
            }

            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return RedirectToAction("Index");

            room.Name = input.Name;
            room.Capacity = input.Capacity;
            room.Price = input.Price;
            room.Free = !string.IsNullOrEmpty(free) && free.ToLower() == "true";

            await _context.SaveChangesAsync();

            ViewBag.Title = "Запазено";
            ViewBag.SuccessTitle = "Промените са запазени";
            ViewBag.SuccessMessage = $"Промените са запазени успешно за стаята {room.Name}!";
            ViewBag.SuccessLink = "/rooms";
            ViewBag.SuccessLinkText = "Назад към стаи";
            return View("Success");
        }

        [HttpPost("delete-room/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "rooms";

            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return RedirectToAction("Index");

            var name = room.Name;
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            ViewBag.Title = "Rooms";
            ViewBag.SuccessTitle = "Успешно изтрита стая";
            ViewBag.SuccessMessage = $"Стаята {name} е изтрита успешно!";
            ViewBag.SuccessLink = "/rooms";
            ViewBag.SuccessLinkText = "Назад към стаи";
            return View("Success");
        }
    }
}
