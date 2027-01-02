using System.Text.Json;
using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

// Manages the shopping cart stored in session
public class CartController : Controller
{
    private readonly string _connStr;

    public CartController(IConfiguration config)
    {
        _connStr = config.GetConnectionString("Gearhub")!;
    }

    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("UserRole") == "Admin")
            return RedirectToAction("Dashboard", "Admin");

        if (HttpContext.Session.GetInt32("UserId") == null)
        {
            TempData["Error"] = "Please log in to view your cart.";
            return RedirectToAction("Login", "Account");
        }

        var cart = GetCart();
        decimal subtotal = cart.Sum(i => i.Price * i.Quantity);
        decimal discount = CalculateBundleDiscount(cart, subtotal);

        ViewBag.Subtotal = subtotal;
        ViewBag.BundleDiscount = discount;
        ViewBag.Total = subtotal - discount;

        return View(cart);
    }

    [HttpPost]
    public IActionResult Add(int productId, int quantity = 1)
    {
        if (HttpContext.Session.GetString("UserRole") == "Admin")
            return RedirectToAction("Dashboard", "Admin");

        if (HttpContext.Session.GetInt32("UserId") == null)
        {
            TempData["Error"] = "Please log in to add items to your cart.";
            return RedirectToAction("Login", "Account");
        }

        var product = GetProductById(productId);
        if (product == null || quantity < 1 || product.StockQuantity < quantity)
        {
            TempData["Error"] = "Product unavailable or insufficient stock.";
            return RedirectToAction("Index", "Product");
        }

        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.ProductId == productId);

        if (item != null)
        {
            if (item.Quantity + quantity > product.StockQuantity)
            {
                TempData["Error"] = $"Only {product.StockQuantity} unit(s) available in stock.";
                return RedirectToAction("Index");
            }
            item.Quantity += quantity;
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
            var product = GetProductById(productId);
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

    private Product? GetProductById(int productId)
    {
        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using var cmd = new SqlCommand("SELECT ProductId, CategoryId, Name, Price, StockQuantity FROM dbo.Product WHERE ProductId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", productId);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new Product
        {
            ProductId = (int)reader["ProductId"],
            CategoryId = (int)reader["CategoryId"],
            Name = reader["Name"].ToString()!,
            Price = (decimal)reader["Price"],
            StockQuantity = (int)reader["StockQuantity"]
        };
    }

    // Read cart list from session JSON
    private List<CartItem> GetCart()
    {
        var json = HttpContext.Session.GetString("Cart");
        return string.IsNullOrEmpty(json)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
    }

    private void SaveCart(List<CartItem> cart)
    {
        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
    }

    // Business Feature 1: 10% Gaming Setup Bundle discount (Keyboard + Mouse + Headset)
    public static decimal CalculateBundleDiscount(List<CartItem> cart, decimal subtotal)
    {
        bool hasKeyboard = cart.Any(c => c.CategoryId == 1);
        bool hasMouse = cart.Any(c => c.CategoryId == 2);
        bool hasHeadset = cart.Any(c => c.CategoryId == 3);

        return (hasKeyboard && hasMouse && hasHeadset) ? Math.Round(subtotal * 0.10m, 2) : 0m;
    }
}
