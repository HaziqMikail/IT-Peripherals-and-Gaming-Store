using System.Data;
using System.Text.Json;
using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

public class CheckoutController : Controller
{
    private readonly string _connStr;

    public CheckoutController(IConfiguration config)
    {
        _connStr = config.GetConnectionString("Gearhub")!;
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("UserRole") == "Admin")
        {
            return RedirectToAction("Dashboard", "Admin");
        }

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

        var itemsJson = JsonSerializer.Serialize(cart.Select(c => new
        {
            c.ProductId,
            c.Quantity,
            UnitPrice = c.Price
        }));

        try
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            using var cmd = new SqlCommand("dbo.usp_PlaceOrder", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", userId.Value);
            cmd.Parameters.AddWithValue("@TotalAmount", model.Total);
            cmd.Parameters.AddWithValue("@DeliveryName", model.DeliveryName);
            cmd.Parameters.AddWithValue("@DeliveryAddress", model.Address);
            cmd.Parameters.AddWithValue("@DeliveryPhone", model.Phone);
            cmd.Parameters.AddWithValue("@ItemsJson", itemsJson);

            int newOrderId = Convert.ToInt32(cmd.ExecuteScalar());
            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Confirmation", new { id = newOrderId });
        }
        catch (SqlException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index", "Cart");
        }
    }

    public IActionResult Confirmation(int id)
    {
        Order? order = null;

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using (var cmd = new SqlCommand(@"SELECT o.OrderId, o.UserId, ISNULL(o.DeliveryName, u.FullName), o.OrderDate, o.TotalAmount, o.Status
                                          FROM dbo.Orders o
                                          INNER JOIN dbo.AppUser u ON o.UserId = u.UserId
                                          WHERE o.OrderId = @Id", conn))
        {
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                order = new Order
                {
                    OrderId = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    CustomerName = reader.GetString(2),
                    OrderDate = reader.GetDateTime(3),
                    TotalAmount = reader.GetDecimal(4),
                    Status = reader.GetString(5)
                };
            }
        }

        if (order == null)
        {
            return NotFound();
        }

        using (var itemCmd = new SqlCommand(@"SELECT oi.OrderItemId, oi.OrderId, oi.ProductId, p.Name, oi.Quantity, oi.UnitPrice
                                              FROM dbo.OrderItem oi
                                              INNER JOIN dbo.Product p ON oi.ProductId = p.ProductId
                                              WHERE oi.OrderId = @Id", conn))
        {
            itemCmd.Parameters.AddWithValue("@Id", id);
            using var reader = itemCmd.ExecuteReader();
            while (reader.Read())
            {
                order.Items.Add(new OrderItem
                {
                    OrderItemId = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    ProductName = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    UnitPrice = reader.GetDecimal(5)
                });
            }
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
