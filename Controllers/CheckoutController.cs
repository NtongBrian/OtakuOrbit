using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtakuOrbit.Data;
using OtakuOrbit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OtakuOrbit.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "CartSessionId";

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Checkout
        public async Task<IActionResult> Index()
        {
            var customerId = HttpContext.Session.GetInt32("UserId");
            var sessionId = GetCartSessionId();

            // If you require login for checkout, redirect to login
            if (!customerId.HasValue)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Checkout") });
            }

            List<CartItem> cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.CustomerId == customerId.Value)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty. Add items before checkout.";
                return RedirectToAction("Index", "Cart");
            }

            var viewModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                Subtotal = cartItems.Sum(c => c.TotalPrice),
                ShippingCost = 5.99m
            };

            viewModel.UpdateCalculations();

            return View(viewModel);
        }

        // POST: /Checkout/Process
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Process(CheckoutViewModel model)
        {
            var customerId = HttpContext.Session.GetInt32("UserId");
            var sessionId = GetCartSessionId();

            // server-side cleanup: keep only digits in card number
            model.CardNumber = System.Text.RegularExpressions.Regex.Replace(model.CardNumber ?? "", @"\D", "");

            // If not logged in → cannot process checkout
            if (!customerId.HasValue)
            {
                TempData["ErrorMessage"] = "Please log in to complete your purchase.";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Checkout") });
            }

            // Remove any accidental ModelState errors for UI-only fields
            if (ModelState.ContainsKey(nameof(model.CardBrand)))
                ModelState[nameof(model.CardBrand)].Errors.Clear();
            if (ModelState.ContainsKey(nameof(model.CardLast4)))
                ModelState[nameof(model.CardLast4)].Errors.Clear();

            // Populate safe preview fields from the card number
            model.PopulateCardPreview(model.CardNumber);

            // Always load cart by CustomerId for logged-in user
            List<CartItem> cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.CustomerId == customerId.Value)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            // Recalculate summary server-side to avoid trusting client values
            model.CartItems = cartItems;
            model.Subtotal = cartItems.Sum(c => c.TotalPrice);
            model.ShippingCost = 5.99m;
            model.UpdateCalculations(); // sets Tax + Total

            if (ModelState.IsValid)
            {
                // ============================
                // Create Order
                // ============================
                var order = new Order
                {
                    CustomerId = customerId.Value,
                    OrderNumber = GenerateOrderNumber(customerId.Value),
                    CustomerName = model.FullName,
                    CustomerEmail = model.Email,
                    CustomerPhone = model.Phone,
                    ShippingAddress = model.Address,
                    City = model.City,
                    PostalCode = model.PostalCode,
                    Country = model.Country,
                    Subtotal = model.Subtotal,
                    ShippingCost = model.ShippingCost,
                    Tax = model.Tax,
                    Total = model.Total,
                    PaymentMethod = "Credit Card",
                    PaymentStatus = "Completed",
                    OrderStatus = "Processing",
                    OrderDate = DateTime.UtcNow
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // ============================
                // Create Order Items + update stock
                // ============================
                foreach (var cartItem in cartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = cartItem.ProductId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.Product.Price,
                        TotalPrice = cartItem.TotalPrice
                    };

                    _context.OrderItems.Add(orderItem);

                    // reduce available stock if tracked
                    if (cartItem.Product != null)
                    {
                        cartItem.Product.StockQuantity -= cartItem.Quantity;
                    }
                }

                // ============================
                // Clear user's cart
                // ============================
                var itemsToRemove = await _context.CartItems
                    .Where(c => c.CustomerId == customerId.Value)
                    .ToListAsync();

                if (itemsToRemove.Any())
                {
                    _context.CartItems.RemoveRange(itemsToRemove);
                }

                await _context.SaveChangesAsync();

                // Clear session cart key & cookie (so new session cart is fresh)
                HttpContext.Session.Remove(CartSessionKey);
                Response.Cookies.Delete("CartSessionId");

                TempData["OrderNumber"] = order.OrderNumber;
                TempData["OrderTotal"] = order.Total.ToString("C");

                return RedirectToAction("Confirmation", new { id = order.Id });
            }

            // ============================
            // If model invalid → show checkout with errors
            // ============================
            // Make sure summary is still correct
            model.CartItems = cartItems;
            model.Subtotal = cartItems.Sum(c => c.TotalPrice);
            model.ShippingCost = 5.99m;
            model.UpdateCalculations();

            return View("Index", model);
        }

        // GET: /Checkout/Confirmation/{id}
        public async Task<IActionResult> Confirmation(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }

        // Helper: Session cart id (+ optional merge)
        private string GetCartSessionId()
        {
            var sessionId = HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(sessionId))
            {
                sessionId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString(CartSessionKey, sessionId);
            }

            // OPTIONAL: if user is logged in, attach any leftover guest items to them
            var customerId = HttpContext.Session.GetInt32("UserId");
            if (customerId.HasValue)
            {
                var sessionItems = _context.CartItems
                    .Where(c => c.SessionId == sessionId && c.CustomerId == null)
                    .ToList();

                foreach (var item in sessionItems)
                {
                    item.CustomerId = customerId.Value;
                }

                if (sessionItems.Any())
                {
                    _context.SaveChanges();
                }
            }

            return sessionId;
        }

        private string GenerateOrderNumber(int customerId)
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{customerId}";
        }
    }
}
