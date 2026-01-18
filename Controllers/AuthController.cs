using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtakuOrbit.Data;
using OtakuOrbit.Models;
using System.Threading.Tasks;

namespace OtakuOrbit.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("AdminEmail") != null)
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            if (HttpContext.Session.GetString("UserEmail") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: /Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            // Check Admin
            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(a => a.Email == email && a.Password == password);

            if (admin != null)
            {
                HttpContext.Session.SetString("AdminEmail", admin.Email);
                HttpContext.Session.SetString("AdminName", admin.Name);
                HttpContext.Session.SetInt32("AdminId", admin.Id);
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            // Check Customer
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Email == email && c.Password == password);

            if (customer != null)
            {
                HttpContext.Session.SetString("UserEmail", customer.Email);
                HttpContext.Session.SetString("UserName", customer.FullName);
                HttpContext.Session.SetInt32("UserId", customer.Id);
                return RedirectToAction("Index", "Home");
            }

            TempData["ErrorMessage"] = "Invalid email or password";
            return View();
        }

        // POST: /Logout
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Logged out successfully";
            return RedirectToAction("Index", "Home");
        }
    }
}