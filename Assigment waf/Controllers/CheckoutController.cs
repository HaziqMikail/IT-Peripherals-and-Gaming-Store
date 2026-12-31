using System.Text.Json;
using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class CheckoutController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        if (HttpContext.Session.GetInt32("UserId") == null)
        {
            TempData["Error"] = "Please log in to checkout.";
            return RedirectToAction("Login", "Account");
        }

        var cart = GetCart();
        if (!cart.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        var subtotal = cart.Sum(i => i.Price * i.Quantity);
        var discount = CartController.CalculateBundleDiscount(cart, subtotal);

        var model = new CheckoutViewModel
        {
            DeliveryName = HttpContext.Session.GetString("UserName") ?? string.Empty,
            Subtotal = subtotal,
            BundleDiscount = discount,
            Total = subtotal - discount
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult Index(CheckoutViewModel model)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var cart = GetCart();
        if (!cart.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        var subtotal = cart.Sum(i => i.Price * i.Quantity);
        var discount = CartController.CalculateBundleDiscount(cart, subtotal);
        model.Subtotal = subtotal;
        model.BundleDiscount = discount;
        model.Total = subtotal - discount;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        foreach (var item in cart)
        {
            var product = Product.All.FirstOrDefault(p => p.ProductId == item.ProductId);
            if (product == null || product.StockQuantity < item.Quantity)
            {
                TempData["Error"] = $"Insufficient stock for {item.ProductName}.";
                return RedirectToAction("Index", "Cart");
            }
        }

        int nextOrderId = Order.All.Any() ? Order.All.Max(o => o.OrderId) + 1 : 1;
        var order = new Order
        {
            OrderId = nextOrderId,
            UserId = userId.Value,
            CustomerName = model.DeliveryName,
            OrderDate = DateTime.Now,
            TotalAmount = model.Total,
            Status = "Paid"
        };

        int nextItemId = 1;
        foreach (var item in cart)
        {
            var product = Product.All.First(p => p.ProductId == item.ProductId);
            product.StockQuantity -= item.Quantity;

            order.Items.Add(new OrderItem
            {
                OrderItemId = nextItemId++,
                OrderId = nextOrderId,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.Price
            });
        }

        Order.All.Add(order);
        HttpContext.Session.Remove("Cart");

        return RedirectToAction("Confirmation", new { id = order.OrderId });
    }

    public IActionResult Confirmation(int id)
    {
        var order = Order.All.FirstOrDefault(o => o.OrderId == id);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    private List<CartItem> GetCart()
    {
        var json = HttpContext.Session.GetString("Cart");
        return string.IsNullOrEmpty(json)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
    }
}
