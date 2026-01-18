using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtakuOrbit.Data;
using System.Threading.Tasks;

namespace OtakuOrbit.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["TotalProducts"] = await _context.Products.CountAsync();
            ViewData["TotalCategories"] = await _context.Categories.CountAsync();
            ViewData["TotalOrders"] = await _context.Orders.CountAsync();

            // Prevent null SumAsync crash
            var totalRevenue = await _context.Orders.AnyAsync()
                ? await _context.Orders.SumAsync(o => o.Total)
                : 0;

            ViewData["TotalRevenue"] = totalRevenue;

            ViewData["FeaturedProducts"] = await _context.Products.CountAsync(p => p.IsFeatured);
            ViewData["LimitedEdition"] = await _context.Products.CountAsync(p => p.IsLimitedEdition);

            return View();
        }
    }
}
