using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SystemForManagingHotel.Data;
using SystemForManagingHotel.Models;
using Microsoft.Extensions.Configuration;

namespace SystemForManagingHotel.Controllers
{
    [Route("employees")]
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public EmployeesController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        private bool IsAdmin()
        {
            var username = HttpContext.Session.GetString("username");
            return username == _configuration["HotelSettings:AdminName"];
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string search)
        {
            if (!IsAdmin())
            {
                ViewBag.ErrorTitle = "Достъпът е отказан";
                ViewBag.ErrorMessage = "Нямате права за достъп до тази страница.";
                ViewBag.ErrorLink = "/home";
                ViewBag.ErrorLinkText = "Към начална страница";
                return View("~/Views/Shared/Error.cshtml");
            }

            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Служители";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "employees";
            ViewBag.SearchName = search;

            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(e => 
                    EF.Functions.Like(e.Username, $"{search}%") ||
                    EF.Functions.Like(e.Realname, $"{search}%") ||
                    EF.Functions.Like(e.Email, $"{search}%"));
            }

            var employees = await query.ToListAsync();
            return View(employees);
        }

        [HttpGet("create-employee")]
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Нов служител";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "employees";

            return View();
        }

        [HttpPost("create-employee")]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "employees";

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Нов служител";
                ViewBag.Style = "/public/menu.css";
                return View(employee);
            }

            var existing = await _context.Employees.FirstOrDefaultAsync(e => e.Username == employee.Username);
            if (existing != null)
            {
                ViewBag.Title = "Грешка";
                ViewBag.ErrorTitle = "Грешка при създаване на служител";
                ViewBag.ErrorMessage = $"Служител с потребителско име {employee.Username} вече съществува!";
                ViewBag.ErrorLink = "/employees/create-employee";
                ViewBag.ErrorLinkText = "Опитайте отново";
                return View("~/Views/Shared/Error.cshtml");
            }

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            ViewBag.Title = "Създаден служител";
            ViewBag.SuccessTitle = "Служителят е създаден";
            ViewBag.SuccessMessage = $"Служител {employee.Realname} е създаден успешно!";
            ViewBag.SuccessLink = "/employees/create-employee";
            ViewBag.SuccessLinkText = "Създай друг служител";
            return View("~/Views/Shared/Success.cshtml");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return RedirectToAction("Index");

            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Title = "Редактиране на служител";
            ViewBag.Style = "/public/menu.css";
            ViewBag.Page = "employees";

            return View(employee);
        }

        [HttpPost("edit-employee/{id}")]
        public async Task<IActionResult> Edit(int id, Employee input)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "employees";

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Редактиране на служител";
                ViewBag.Style = "/public/menu.css";
                return View(input);
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return RedirectToAction("Index");

            employee.Username = input.Username;
            employee.Realname = input.Realname;
            employee.Email = input.Email;
            employee.Egn = input.Egn;
            employee.Password = input.Password;

            await _context.SaveChangesAsync();

            ViewBag.Title = "Запазено";
            ViewBag.SuccessTitle = "Промените са запазени";
            ViewBag.SuccessMessage = $"Промените са запазени успешно за служител {employee.Realname}!";
            ViewBag.SuccessLink = "/employees";
            ViewBag.SuccessLinkText = "Назад към служители";
            return View("~/Views/Shared/Success.cshtml");
        }

        [HttpPost("delete-employee/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");
            ViewBag.Username = HttpContext.Session.GetString("username");
            ViewBag.Page = "employees";

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return RedirectToAction("Index");

            var name = employee.Realname;
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            ViewBag.Title = "Служители";
            ViewBag.SuccessTitle = "Успешно изтрит служител";
            ViewBag.SuccessMessage = $"Служител {name} е изтрит успешно!";
            ViewBag.SuccessLink = "/employees";
            ViewBag.SuccessLinkText = "Назад към служители";
            return View("~/Views/Shared/Success.cshtml");
        }
    }
}
