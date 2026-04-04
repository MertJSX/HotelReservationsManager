using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SystemForManagingHotel.Data;
using SystemForManagingHotel.Models;

namespace SystemForManagingHotel.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomersController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAuthenticated() => !string.IsNullOrEmpty(HttpContext.Session.GetString("username"));

        [HttpGet("customers")]
        public async Task<IActionResult> Index(string search)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Клиенти";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "customers";
            ViewBag.SearchName = search;

            var query = _context.Customers.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => 
                    EF.Functions.Like(c.Realname, $"{search}%") ||
                    EF.Functions.Like(c.Email, $"{search}%") ||
                    EF.Functions.Like(c.Egn, $"{search}%"));
            }

            var customers = await query.ToListAsync();
            return View(customers);
        }

        [HttpGet("api/customers/search")]
        public async Task<IActionResult> SearchCustomers(string query)
        {
            if (!IsAuthenticated()) return Unauthorized();

            var q = _context.Customers.AsQueryable();
            if (!string.IsNullOrEmpty(query))
            {
                q = q.Where(c => EF.Functions.Like(c.Egn, $"%{query}%") || EF.Functions.Like(c.Realname, $"%{query}%"));
            }
            
            var result = await q.Select(c => new { egn = c.Egn, name = c.Realname }).Take(20).ToListAsync();
            return Json(result);
        }

        [HttpGet("create-customer")]
        public IActionResult Create()
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Нов клиент";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "customers";

            return View();
        }

        [HttpPost("create-customer")]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "customers";

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Нов клиент";
                ViewBag.Style = "/public/menu.css";
                return View(customer);
            }

            var existing = await _context.Customers.FirstOrDefaultAsync(c => c.Egn == customer.Egn);
            if (existing != null)
            {
                ViewBag.Title = "Грешка";
                ViewBag.ErrorTitle = "Грешка при създаване на клиент";
                ViewBag.ErrorMessage = $"Клиент с ЕГН {customer.Egn} вече съществува!";
                ViewBag.ErrorLink = "/create-customer";
                ViewBag.ErrorLinkText = "Създайте друг клиент";
                return View("Error");
            }

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            ViewBag.Title = "Създаден клиент";
            ViewBag.SuccessTitle = "Клиентът е създаден";
            ViewBag.SuccessMessage = $"Клиент с име {customer.Realname} е създаден успешно!";
            ViewBag.SuccessLink = "/create-customer";
            ViewBag.SuccessLinkText = "Създай друг клиент";
            return View("Success");
        }

        [HttpGet("customers/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return RedirectToAction("Index");

            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Редактиране на клиент";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "customers";

            return View(customer);
        }

        [HttpPost("edit-customer/{id}")]
        public async Task<IActionResult> Edit(int id, Customer input)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "customers";

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Редактиране на клиент";
                ViewBag.Style = "/public/menu.css";
                return View(input);
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return RedirectToAction("Index");

            customer.Realname = input.Realname;
            customer.Email = input.Email;
            customer.Egn = input.Egn;
            customer.IsAdult = input.IsAdult;

            await _context.SaveChangesAsync();

            ViewBag.Title = "Запазено";
            ViewBag.SuccessTitle = "Промените са запазени";
            ViewBag.SuccessMessage = $"Промените са запазени успешно за клиента {customer.Realname}!";
            ViewBag.SuccessLink = "/customers";
            ViewBag.SuccessLinkText = "Назад към клиенти";
            return View("Success");
        }

        [HttpPost("delete-customer/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "customers";

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return RedirectToAction("Index");

            var name = customer.Realname;
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            ViewBag.Title = "Клиенти";
            ViewBag.SuccessTitle = "Успешно изтрит клиент";
            ViewBag.SuccessMessage = $"Клиентът {name} е изтрит успешно!";
            ViewBag.SuccessLink = "/customers";
            ViewBag.SuccessLinkText = "Назад към клиенти";
            return View("Success");
        }
    }
}
