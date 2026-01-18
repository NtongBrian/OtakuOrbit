using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtakuOrbit.Data;
using OtakuOrbit.Models;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace OtakuOrbit.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get featured products for homepage
            var featuredProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.AnimeSeries)
                .Where(p => p.IsFeatured)
                .Take(6)
                .ToListAsync();

            // Get categories for navigation
            var categories = await _context.Categories
                .Take(5)
                .ToListAsync();

            // Get anime series for showcase
            var animeSeries = await _context.AnimeSeries
                .Take(4)
                .ToListAsync();

            // Pass data to view using ViewBag
            ViewBag.FeaturedProducts = featuredProducts;
            ViewBag.Categories = categories;
            ViewBag.AnimeSeries = animeSeries;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [HttpGet]
        public IActionResult About()
        {
            ViewData["Title"] = "About";
            return View();
        }

        // GET: /Home/Contact
        [HttpGet]
        public IActionResult Contact()
        {
            ViewData["Title"] = "Contact";
            return View(new ContactViewModel());
        }

        // POST: /Home/Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Contact";
                return View(model);
            }

            // TODO: wire up email, database save, or external service here.
            // Example: await _emailSender.SendContactEmailAsync(model);

            TempData["SuccessMessage"] = "Thanks � your message has been sent. We'll get back to you soon!";
            return RedirectToAction(nameof(Contact));
        }
    }
}