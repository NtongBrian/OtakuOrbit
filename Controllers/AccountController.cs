using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtakuOrbit.Data;
using OtakuOrbit.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace OtakuOrbit.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public async Task<IActionResult> Register(Customer customer)
        {
            // Check if email exists
            var exists = await _context.Customers
                .AnyAsync(c => c.Email == customer.Email);

            if (exists)
            {
                ModelState.AddModelError("Email", "Email already registered");
                return View(customer);
            }

            if (ModelState.IsValid)
            {
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                // Auto login
                HttpContext.Session.SetString("UserEmail", customer.Email);
                HttpContext.Session.SetString("UserName", customer.FullName);
                HttpContext.Session.SetInt32("UserId", customer.Id);

                return RedirectToAction("Index", "Home");
            }

            return View(customer);
        }

        // GET: /Account/Profile
        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Auth");

            var customer = await _context.Customers.FindAsync(userId);
            if (customer == null) return RedirectToAction("Login", "Auth");

            // Get orders for this customer
            var orders = await _context.Orders
                .Where(o => o.CustomerId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            ViewBag.Orders = orders;
            return View(customer);
        }
    }
}