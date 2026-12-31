using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

public class OrderController : Controller
{
    private readonly string _connStr;

    public OrderController(IConfiguration config)
    {
        _connStr = config.GetConnectionString("Gearhub")!;
    }

    public IActionResult History()
    {
        if (HttpContext.Session.GetString("UserRole") == "Admin")
        {
            return RedirectToAction("Orders", "Admin");
        }

        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            TempData["Error"] = "Please log in to view your order history.";
            return RedirectToAction("Login", "Account");
        }

        var orders = new List<Order>();

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using (var cmd = new SqlCommand(@"SELECT OrderId, UserId, OrderDate, TotalAmount, Status
                                          FROM dbo.Orders
                                          WHERE UserId = @UserId
                                          ORDER BY OrderDate DESC", conn))
        {
            cmd.Parameters.AddWithValue("@UserId", userId.Value);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(new Order
                {
                    OrderId = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    OrderDate = reader.GetDateTime(2),
                    TotalAmount = reader.GetDecimal(3),
                    Status = reader.GetString(4)
                });
            }
        }

        foreach (var order in orders)
        {
            using var itemCmd = new SqlCommand(@"SELECT oi.OrderItemId, oi.OrderId, oi.ProductId, p.Name, oi.Quantity, oi.UnitPrice
                                                 FROM dbo.OrderItem oi
                                                 INNER JOIN dbo.Product p ON oi.ProductId = p.ProductId
                                                 WHERE oi.OrderId = @OrderId", conn);
            itemCmd.Parameters.AddWithValue("@OrderId", order.OrderId);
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

        return View(orders);
    }
}
