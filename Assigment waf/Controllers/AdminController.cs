using System.Data;
using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

public class AdminController : Controller
{
    private readonly string _connStr;

    public AdminController(IConfiguration config)
    {
        _connStr = config.GetConnectionString("Gearhub")!;
    }

    private bool IsAdmin() => HttpContext.Session.GetString("UserRole") == "Admin";

    public IActionResult Dashboard()
    {
        if (!IsAdmin())
        {
            TempData["Error"] = "Admin access required.";
            return RedirectToAction("Login", "Account");
        }

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using (var cmd = new SqlCommand(@"SELECT
                ISNULL((SELECT SUM(TotalAmount) FROM dbo.Orders), 0),
                (SELECT COUNT(1) FROM dbo.Orders),
                (SELECT COUNT(1) FROM dbo.Product),
                ISNULL((SELECT SUM(StockQuantity) FROM dbo.Product), 0)", conn))
        using (var reader = cmd.ExecuteReader())
        {
            if (reader.Read())
            {
                ViewBag.TotalSales = reader.GetDecimal(0);
                ViewBag.TotalOrders = reader.GetInt32(1);
                ViewBag.TotalProducts = reader.GetInt32(2);
                ViewBag.TotalStock = reader.GetInt32(3);
            }
        }

        ViewBag.LowStockProducts = GetLowStockList(conn, 5);

        var recentOrders = new List<Order>();
        using (var cmd = new SqlCommand(@"SELECT TOP 5 o.OrderId, o.UserId, u.FullName, o.OrderDate, o.TotalAmount, o.Status
                                          FROM dbo.Orders o
                                          INNER JOIN dbo.AppUser u ON o.UserId = u.UserId
                                          ORDER BY o.OrderDate DESC", conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                recentOrders.Add(new Order
                {
                    OrderId = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    CustomerName = reader.GetString(2),
                    OrderDate = reader.GetDateTime(3),
                    TotalAmount = reader.GetDecimal(4),
                    Status = reader.GetString(5)
                });
            }
        }
        ViewBag.RecentOrders = recentOrders;

        return View();
    }

    public IActionResult Products()
    {
        if (!IsAdmin())
        {
            TempData["Error"] = "Admin access required.";
            return RedirectToAction("Login", "Account");
        }

        var products = new List<Product>();
        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using var cmd = new SqlCommand("SELECT ProductId, CategoryId, Name, ISNULL(Description, ''), Price, StockQuantity, ISNULL(ImagePath, '') FROM dbo.Product ORDER BY ProductId", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Product
            {
                ProductId = reader.GetInt32(0),
                CategoryId = reader.GetInt32(1),
                Name = reader.GetString(2),
                Description = reader.GetString(3),
                Price = reader.GetDecimal(4),
                StockQuantity = reader.GetInt32(5),
                ImagePath = reader.GetString(6)
            });
        }

        return View(products);
    }

    [HttpGet]
    public IActionResult CreateProduct()
    {
        if (!IsAdmin())
        {
            TempData["Error"] = "Admin access required.";
            return RedirectToAction("Login", "Account");
        }

        ViewBag.Categories = GetCategories();
        return View("ProductForm", new ProductFormViewModel());
    }

    [HttpPost]
    public IActionResult CreateProduct(ProductFormViewModel model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = GetCategories();
            return View("ProductForm", model);
        }

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using var cmd = new SqlCommand(@"INSERT INTO dbo.Product (CategoryId, Name, Description, Price, StockQuantity)
                                         VALUES (@CategoryId, @Name, @Description, @Price, @StockQuantity)", conn);
        cmd.Parameters.AddWithValue("@CategoryId", model.CategoryId);
        cmd.Parameters.AddWithValue("@Name", model.Name.Trim());
        cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Price", model.Price);
        cmd.Parameters.AddWithValue("@StockQuantity", model.StockQuantity);
        cmd.ExecuteNonQuery();

        TempData["Success"] = "Product created.";
        return RedirectToAction("Products");
    }

    [HttpGet]
    public IActionResult EditProduct(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        ProductFormViewModel? model = null;
        using (var cmd = new SqlCommand("SELECT ProductId, CategoryId, Name, ISNULL(Description, ''), Price, StockQuantity FROM dbo.Product WHERE ProductId = @Id", conn))
        {
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                model = new ProductFormViewModel
                {
                    ProductId = reader.GetInt32(0),
                    CategoryId = reader.GetInt32(1),
                    Name = reader.GetString(2),
                    Description = reader.GetString(3),
                    Price = reader.GetDecimal(4),
                    StockQuantity = reader.GetInt32(5)
                };
            }
        }

        if (model == null) return NotFound();

        ViewBag.Categories = GetCategories();
        return View("ProductForm", model);
    }

    [HttpPost]
    public IActionResult EditProduct(ProductFormViewModel model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = GetCategories();
            return View("ProductForm", model);
        }

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using var cmd = new SqlCommand(@"UPDATE dbo.Product
                                         SET CategoryId = @CategoryId, Name = @Name, Description = @Description, Price = @Price, StockQuantity = @StockQuantity
                                         WHERE ProductId = @ProductId", conn);
        cmd.Parameters.AddWithValue("@ProductId", model.ProductId);
        cmd.Parameters.AddWithValue("@CategoryId", model.CategoryId);
        cmd.Parameters.AddWithValue("@Name", model.Name.Trim());
        cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Price", model.Price);
        cmd.Parameters.AddWithValue("@StockQuantity", model.StockQuantity);
        cmd.ExecuteNonQuery();

        TempData["Success"] = "Product updated.";
        return RedirectToAction("Products");
    }

    [HttpPost]
    public IActionResult DeleteProduct(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        try
        {
            using var cmd = new SqlCommand("DELETE FROM dbo.Product WHERE ProductId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            TempData["Success"] = "Product deleted.";
        }
        catch (SqlException)
        {
            TempData["Error"] = "Cannot delete product because it has existing orders.";
        }

        return RedirectToAction("Products");
    }

    public IActionResult Orders()
    {
        if (!IsAdmin())
        {
            TempData["Error"] = "Admin access required.";
            return RedirectToAction("Login", "Account");
        }

        var orders = new List<Order>();
        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using var cmd = new SqlCommand(@"SELECT o.OrderId, o.UserId, u.FullName, o.OrderDate, o.TotalAmount, o.Status
                                         FROM dbo.Orders o
                                         INNER JOIN dbo.AppUser u ON o.UserId = u.UserId
                                         ORDER BY o.OrderDate DESC", conn);
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                orders.Add(new Order
                {
                    OrderId = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    CustomerName = reader.GetString(2),
                    OrderDate = reader.GetDateTime(3),
                    TotalAmount = reader.GetDecimal(4),
                    Status = reader.GetString(5)
                });
            }
        }

        foreach (var order in orders)
        {
            using var itemCmd = new SqlCommand("SELECT OrderItemId, OrderId, ProductId, Quantity, UnitPrice FROM dbo.OrderItem WHERE OrderId = @OrderId", conn);
            itemCmd.Parameters.AddWithValue("@OrderId", order.OrderId);
            using var reader = itemCmd.ExecuteReader();
            while (reader.Read())
            {
                order.Items.Add(new OrderItem
                {
                    OrderItemId = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    Quantity = reader.GetInt32(3),
                    UnitPrice = reader.GetDecimal(4)
                });
            }
        }

        return View(orders);
    }

    public IActionResult LowStock(int threshold = 5)
    {
        if (!IsAdmin())
        {
            TempData["Error"] = "Admin access required.";
            return RedirectToAction("Login", "Account");
        }

        ViewBag.Threshold = threshold;
        using var conn = new SqlConnection(_connStr);
        conn.Open();

        var lowStock = GetLowStockList(conn, threshold);
        return View(lowStock);
    }

    private List<Product> GetLowStockList(SqlConnection conn, int threshold)
    {
        var list = new List<Product>();
        using var cmd = new SqlCommand("dbo.usp_GetLowStockProducts", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Threshold", threshold);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Product
            {
                ProductId = reader.GetInt32(0),
                CategoryId = reader.GetInt32(1),
                Name = reader.GetString(3),
                Description = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                Price = reader.GetDecimal(5),
                StockQuantity = reader.GetInt32(6),
                ImagePath = reader.IsDBNull(7) ? string.Empty : reader.GetString(7)
            });
        }

        return list;
    }

    private List<Category> GetCategories()
    {
        var categories = new List<Category>();
        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using var cmd = new SqlCommand("SELECT CategoryId, Name FROM dbo.Category ORDER BY CategoryId", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            categories.Add(new Category
            {
                CategoryId = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return categories;
    }
}
