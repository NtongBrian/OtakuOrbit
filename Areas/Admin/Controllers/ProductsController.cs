using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using OtakuOrbit.Data;
using OtakuOrbit.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace OtakuOrbit.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }


        // ============================================
        // GET: Admin/Products
        // ============================================
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.AnimeSeries)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();

            return View(products);
        }


        // ============================================
        // GET: Admin/Products/Details/5
        // ============================================
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.AnimeSeries)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }


        // ============================================
        // GET: Admin/Products/Create
        // ============================================
        public async Task<IActionResult> Create()
        {
            ViewData["Categories"] = await _context.Categories.ToListAsync();
            ViewData["AnimeSeries"] = await _context.AnimeSeries.ToListAsync();
            return View();
        }



        // ============================================
        // POST: Admin/Products/Create
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model)
        {
            if (!ModelState.IsValid)
            {
                // 👇 IMPORTANT: reload dropdowns before returning view
                ViewData["Categories"] = _context.Categories.ToList();
                ViewData["AnimeSeries"] = _context.AnimeSeries.ToList();
                return View(model);   // ❗ stay on SAME PAGE with errors
            }

            // Handle image upload (optional)
            if (model.ImageFile != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
                string path = Path.Combine(_env.WebRootPath, "uploads/products", fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(path));

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                model.ImageUrl = "/uploads/products/" + fileName;
            }

            model.CreatedDate = DateTime.Now;

            _context.Products.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Product created successfully!";

            // ✅ On SUCCESS: redirect to list
            return RedirectToAction(nameof(Index));   // /Admin/Products/Index
        }


        // ============================================
        // GET: Admin/Products/Edit/5
        // ============================================
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            ViewData["Categories"] = _context.Categories.ToList();
            ViewData["AnimeSeries"] = _context.AnimeSeries.ToList();

            return View(product);
        }


        // ============================================
        // POST: Admin/Products/Edit/5
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Categories"] = _context.Categories.ToList();
                ViewData["AnimeSeries"] = _context.AnimeSeries.ToList();
                return View(model);
            }

            var product = await _context.Products.FindAsync(model.Id);
            if (product == null)
                return NotFound();

            // Update fields
            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;
            product.CategoryId = model.CategoryId;
            product.AnimeSeriesId = model.AnimeSeriesId;
            product.ProductType = model.ProductType;
            product.Size = model.Size;
            product.Color = model.Color;
            product.Material = model.Material;
            product.Manufacturer = model.Manufacturer;
            product.StockQuantity = model.StockQuantity;
            product.IsFeatured = model.IsFeatured;
            product.IsLimitedEdition = model.IsLimitedEdition;
            product.IsPreOrder = model.IsPreOrder;
            product.ReleaseDate = model.ReleaseDate;

            // Handle image update
            if (model.ImageFile != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
                string savePath = Path.Combine(_env.WebRootPath, "uploads/products", fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(savePath));

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                product.ImageUrl = "/uploads/products/" + fileName;
            }

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Product updated successfully!";
            return RedirectToAction(nameof(Index));
        }


        // ============================================
        // GET: Admin/Products/Delete/5
        // ============================================
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }


        // ============================================
        // POST: Admin/Products/DeleteConfirmed
        // ============================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            // Delete image from folder
            if (!string.IsNullOrEmpty(product.ImageUrl) && product.ImageUrl.StartsWith("/uploads"))
            {
                string fullPath = Path.Combine(_env.WebRootPath, product.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Product deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
