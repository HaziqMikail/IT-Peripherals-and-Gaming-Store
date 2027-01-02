using System.Data;
using System.Text.Json;
using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

// Handles delivery form, simulated payment, and order confirmation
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
            return RedirectToAction("Dashboard", "Admin");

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

        decimal subtotal = cart.Sum(i => i.Price * i.Quantity);
        // Business Feature 1: Apply 10% Gaming Setup Bundle discount if eligible
        decimal discount = CartController.CalculateBundleDiscount(cart, subtotal);

        var model = new CheckoutViewModel
        {
            DeliveryName = HttpContext.Session.GetString("UserName") ?? "",
            Subtotal = subtotal,
            BundleDiscount = discount,
            Total = subtotal - discount
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult Index(CheckoutViewModel model)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var cart = GetCart();
        if (!cart.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        decimal subtotal = cart.Sum(i => i.Price * i.Quantity);
        // Business Feature 1: Apply 10% Gaming Setup Bundle discount if eligible
        decimal discount = CartController.CalculateBundleDiscount(cart, subtotal);
        model.Subtotal = subtotal;
        model.BundleDiscount = discount;
        model.Total = subtotal - discount;

        if (!ModelState.IsValid)
            return View(model);

        // Convert cart items to JSON for usp_PlaceOrder
        string itemsJson = JsonSerializer.Serialize(cart.Select(c => new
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

    // Show order summary after checkout
    public IActionResult Confirmation(int id)
    {
        Order? order = null;

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using (var cmd = new SqlCommand(@"SELECT o.OrderId, o.UserId, ISNULL(o.DeliveryName, u.FullName) AS CustomerName, o.OrderDate, o.TotalAmount, o.Status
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
                    OrderId = (int)reader["OrderId"],
                    UserId = (int)reader["UserId"],
                    CustomerName = reader["CustomerName"].ToString()!,
                    OrderDate = (DateTime)reader["OrderDate"],
                    TotalAmount = (decimal)reader["TotalAmount"],
                    Status = reader["Status"].ToString()!
                };
            }
        }

        if (order == null) return NotFound();

        using (var itemCmd = new SqlCommand(@"SELECT oi.*, p.Name AS ProductName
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
                    OrderItemId = (int)reader["OrderItemId"],
                    OrderId = (int)reader["OrderId"],
                    ProductId = (int)reader["ProductId"],
                    ProductName = reader["ProductName"].ToString()!,
                    Quantity = (int)reader["Quantity"],
                    UnitPrice = (decimal)reader["UnitPrice"]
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
