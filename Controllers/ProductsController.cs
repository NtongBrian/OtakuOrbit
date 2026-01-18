using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtakuOrbit.Data;
using OtakuOrbit.Models;
using System.Linq;
using System.Threading.Tasks;

namespace OtakuOrbit.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index(int? category)
        {
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.AnimeSeries)
                .AsQueryable();

            // If category is selected → filter results
            if (category.HasValue)
            {
                products = products.Where(p => p.CategoryId == category.Value);

                // Pass selected category name to view
                var categoryName = await _context.Categories
                    .Where(c => c.Id == category.Value)
                    .Select(c => c.Name)
                    .FirstOrDefaultAsync();

                ViewBag.SelectedCategory = categoryName;
            }

            return View(await products.ToListAsync());
        }


        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.AnimeSeries)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            ViewData["Categories"] = _context.Categories.ToList();
            ViewData["AnimeSeries"] = _context.AnimeSeries.ToList();
            return View();
        }

        
    }
}