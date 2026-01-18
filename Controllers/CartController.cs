using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using OtakuOrbit.Data;
using OtakuOrbit.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace OtakuOrbit.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "CartSessionId";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cart
        public async Task<IActionResult> Index()
        {
            var customerId = HttpContext.Session.GetInt32("UserId");
            var sessionId = GetCartSessionId();

            List<CartItem> cartItems;

            if (customerId.HasValue)
            {
                ViewBag.IsLoggedIn = true;
                // LOGGED-IN USER: Load ALL their cart items
                cartItems = await _context.CartItems
                    .Include(c => c.Product)
                    .Where(c => c.CustomerId == customerId.Value)
                    .OrderByDescending(c => c.AddedDate)
                    .ToListAsync();

                // Merge any guest/session items into user's cart
                var sessionItems = await _context.CartItems
                    .Where(c => c.SessionId == sessionId && c.CustomerId == null)
                    .ToListAsync();

                foreach (var sessionItem in sessionItems)
                {
                    sessionItem.CustomerId = customerId.Value;
                }

                if (sessionItems.Any())
                {
                    await _context.SaveChangesAsync();

                    // Reload to include merged items
                    cartItems = await _context.CartItems
                        .Include(c => c.Product)
                        .Where(c => c.CustomerId == customerId.Value)
                        .OrderByDescending(c => c.AddedDate)
                        .ToListAsync();
                }
            }
            else
            {
                ViewBag.IsLoggedIn = false;
                cartItems = await _context.CartItems
                    .Include(c => c.Product)
                    .Where(c => c.SessionId == sessionId && c.CustomerId == null)
                    .ToListAsync();
            }

            ViewBag.CartTotal = cartItems.Sum(c => c.TotalPrice);
            ViewBag.CartCount = cartItems.Sum(c => c.Quantity);

            return View(cartItems);
        }

        // POST: Cart/Add/5
        [HttpPost]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null || product.StockQuantity < quantity)
            {
                TempData["ErrorMessage"] = "Product not available or insufficient stock";
                return RedirectToAction("Details", "Products", new { id = productId });
            }

            var customerId = HttpContext.Session.GetInt32("UserId");
            var sessionId = GetCartSessionId();

            CartItem existingItem;

            if (customerId.HasValue)
            {
                // Check user's cart
                existingItem = await _context.CartItems
                    .FirstOrDefaultAsync(c =>
                        c.CustomerId == customerId.Value && c.ProductId == productId);
            }
            else
            {
                // Check session cart
                existingItem = await _context.CartItems
                    .FirstOrDefaultAsync(c =>
                        c.SessionId == sessionId && c.ProductId == productId && c.CustomerId == null);
            }

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    SessionId = sessionId,
                    CustomerId = customerId,   // null for guest, set for logged-in
                    ProductId = productId,
                    Quantity = quantity,
                    AddedDate = DateTime.UtcNow // if your model has this
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Added to cart!";
            return RedirectToAction("Index", "Products");
        }

        // POST: Cart/Update/5
        [HttpPost]
        public async Task<IActionResult> Update(int id, int quantity)
        {
            var item = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
            {
                TempData["ErrorMessage"] = "Cart item not found.";
                return RedirectToAction("Index");
            }

            // If the input is negative → convert to positive
            if (quantity < 0)
                quantity = Math.Abs(quantity);

            // If quantity is 0 → remove item
            if (quantity == 0)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Item removed from cart.";
                return RedirectToAction("Index");
            }

            // Validate stock
            if (quantity > item.Product.StockQuantity)
            {
                TempData["ErrorMessage"] =
                    $"Only {item.Product.StockQuantity} units available in stock.";
                return RedirectToAction("Index");
            }

            // ✅ Valid quantity → update ONLY Quantity
            item.Quantity = quantity;

            _context.CartItems.Update(item);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Cart updated!";
            return RedirectToAction("Index");
        }


        // POST: Cart/Remove/5
        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Item removed from cart.";
            }

            return RedirectToAction("Index");
        }

        // POST: Cart/Clear
        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            var sessionId = GetCartSessionId();
            var customerId = HttpContext.Session.GetInt32("UserId");

            IQueryable<CartItem> query;

            if (customerId.HasValue)
            {
                // Clear logged-in user's cart
                query = _context.CartItems.Where(c => c.CustomerId == customerId.Value);
            }
            else
            {
                // Clear guest cart
                query = _context.CartItems.Where(c => c.SessionId == sessionId && c.CustomerId == null);
            }

            var cartItems = await query.ToListAsync();

            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Cart cleared!";
            return RedirectToAction("Index");
        }

        private string GetCartSessionId()
        {
            var sessionId = HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(sessionId))
            {
                sessionId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString(CartSessionKey, sessionId);

                var cookieOptions = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(7),
                    HttpOnly = true,
                    IsEssential = true
                };
                Response.Cookies.Append("CartSessionId", sessionId, cookieOptions);
            }

            return sessionId;
        }
    }
}
