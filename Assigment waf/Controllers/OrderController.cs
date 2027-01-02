using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

// Shows past orders for the logged-in customer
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
            return RedirectToAction("Orders", "Admin");

        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            TempData["Error"] = "Please log in to view your order history.";
            return RedirectToAction("Login", "Account");
        }

        var orders = new List<Order>();

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using (var cmd = new SqlCommand("SELECT * FROM dbo.Orders WHERE UserId = @UserId ORDER BY OrderDate DESC", conn))
        {
            cmd.Parameters.AddWithValue("@UserId", userId.Value);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(new Order
                {
                    OrderId = (int)reader["OrderId"],
                    UserId = (int)reader["UserId"],
                    OrderDate = (DateTime)reader["OrderDate"],
                    TotalAmount = (decimal)reader["TotalAmount"],
                    Status = reader["Status"].ToString()!
                });
            }
        }

        // Load items for each order
        foreach (var order in orders)
        {
            using var itemCmd = new SqlCommand(@"SELECT oi.*, p.Name AS ProductName
                                                 FROM dbo.OrderItem oi
                                                 INNER JOIN dbo.Product p ON oi.ProductId = p.ProductId
                                                 WHERE oi.OrderId = @OrderId", conn);
            itemCmd.Parameters.AddWithValue("@OrderId", order.OrderId);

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

        return View(orders);
    }
}
