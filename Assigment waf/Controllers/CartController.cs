using System.Text.Json;
using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class CartController : Controller
{
    public IActionResult Index()
    {
        if (HttpContext.Session.GetInt32("UserId") == null)
        {
            TempData["Error"] = "Please log in to view your cart.";
            return RedirectToAction("Login", "Account");
        }

        var cart = GetCart();
        var subtotal = cart.Sum(i => i.Price * i.Quantity);
        var discount = CalculateBundleDiscount(cart, subtotal);

        ViewBag.Subtotal = subtotal;
        ViewBag.BundleDiscount = discount;
        ViewBag.Total = subtotal - discount;

        return View(cart);
    }

    [HttpPost]
    public IActionResult Add(int productId, int quantity = 1)
    {
        if (HttpContext.Session.GetInt32("UserId") == null)
        {
            TempData["Error"] = "Please log in to add items to your cart.";
            return RedirectToAction("Login", "Account");
        }

        var product = Product.All.FirstOrDefault(p => p.ProductId == productId);
        if (product == null || product.StockQuantity < quantity || quantity < 1)
        {
            TempData["Error"] = "Product unavailable or insufficient stock.";
            return RedirectToAction("Index", "Product");
        }

        var cart = GetCart();
        var existing = cart.FirstOrDefault(c => c.ProductId == productId);
        if (existing != null)
        {
            if (existing.Quantity + quantity > product.StockQuantity)
            {
                TempData["Error"] = $"Only {product.StockQuantity} unit(s) available in stock.";
                return RedirectToAction("Index");
            }
            existing.Quantity += quantity;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.ProductId,
                CategoryId = product.CategoryId,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = quantity
            });
        }

        SaveCart(cart);
        TempData["Success"] = $"{product.Name} added to cart.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Update(int productId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.ProductId == productId);
        if (item != null)
        {
            var product = Product.All.FirstOrDefault(p => p.ProductId == productId);
            if (quantity <= 0)
            {
                cart.Remove(item);
            }
            else if (product != null && quantity <= product.StockQuantity)
            {
                item.Quantity = quantity;
            }
            else
            {
                TempData["Error"] = "Requested quantity exceeds available stock.";
            }
            SaveCart(cart);
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(c => c.ProductId == productId);
        SaveCart(cart);
        return RedirectToAction("Index");
    }

    public List<CartItem> GetCart()
    {
        var json = HttpContext.Session.GetString("Cart");
        return string.IsNullOrEmpty(json)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
    }

    public void SaveCart(List<CartItem> cart)
    {
        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
    }

    public static decimal CalculateBundleDiscount(List<CartItem> cart, decimal subtotal)
    {
        bool hasKeyboard = cart.Any(c => c.CategoryId == 1);
        bool hasMouse = cart.Any(c => c.CategoryId == 2);
        bool hasHeadset = cart.Any(c => c.CategoryId == 3);

        return (hasKeyboard && hasMouse && hasHeadset) ? Math.Round(subtotal * 0.10m, 2) : 0m;
    }
}
