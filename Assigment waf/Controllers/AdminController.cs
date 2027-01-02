using System.Data;
using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

// Admin-only dashboard, product management, orders, and low-stock report
public class AdminController : Controller
{
    private readonly string _connStr;

    public AdminController(IConfiguration config)
    {
        _connStr = config.GetConnectionString("Gearhub")!;
    }

    private bool IsAdmin() => HttpContext.Session.GetString("UserRole") == "Admin";

    private IActionResult DenyNonAdmin()
    {
        TempData["Error"] = "Admin access required.";
        return RedirectToAction("Login", "Account");
    }

    public IActionResult Dashboard()
    {
        if (!IsAdmin()) return DenyNonAdmin();

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using (var cmd = new SqlCommand("SELECT ISNULL(SUM(TotalAmount), 0) AS TotalSales, COUNT(1) AS TotalOrders FROM dbo.Orders", conn))
        using (var reader = cmd.ExecuteReader())
        {
            if (reader.Read())
            {
                ViewBag.TotalSales = (decimal)reader["TotalSales"];
                ViewBag.TotalOrders = (int)reader["TotalOrders"];
            }
        }

        using (var cmd = new SqlCommand("SELECT COUNT(1) AS TotalProducts, ISNULL(SUM(StockQuantity), 0) AS TotalStock FROM dbo.Product", conn))
        using (var reader = cmd.ExecuteReader())
        {
            if (reader.Read())
            {
                ViewBag.TotalProducts = (int)reader["TotalProducts"];
                ViewBag.TotalStock = (int)reader["TotalStock"];
            }
        }

        // Business Feature 2: Low-Stock Alert (default threshold <= 5)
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
                    OrderId = (int)reader["OrderId"],
                    UserId = (int)reader["UserId"],
                    CustomerName = reader["FullName"].ToString()!,
                    OrderDate = (DateTime)reader["OrderDate"],
                    TotalAmount = (decimal)reader["TotalAmount"],
                    Status = reader["Status"].ToString()!
                });
            }
        }
        ViewBag.RecentOrders = recentOrders;

        return View();
    }

    public IActionResult Products()
    {
        if (!IsAdmin()) return DenyNonAdmin();

        var products = new List<Product>();
        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using var cmd = new SqlCommand("SELECT * FROM dbo.Product ORDER BY ProductId", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Product
            {
                ProductId = (int)reader["ProductId"],
                CategoryId = (int)reader["CategoryId"],
                Name = reader["Name"].ToString()!,
                Description = reader["Description"] == DBNull.Value ? "" : reader["Description"].ToString()!,
                Price = (decimal)reader["Price"],
                StockQuantity = (int)reader["StockQuantity"],
                ImagePath = reader["ImagePath"] == DBNull.Value ? "" : reader["ImagePath"].ToString()!
            });
        }

        return View(products);
    }

    [HttpGet]
    public IActionResult CreateProduct()
    {
        if (!IsAdmin()) return DenyNonAdmin();

        ViewBag.Categories = GetCategories();
        return View("ProductForm", new ProductFormViewModel());
    }

    [HttpPost]
    public IActionResult CreateProduct(ProductFormViewModel model)
    {
        if (!IsAdmin()) return DenyNonAdmin();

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
        if (!IsAdmin()) return DenyNonAdmin();

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        ProductFormViewModel? model = null;
        using (var cmd = new SqlCommand("SELECT * FROM dbo.Product WHERE ProductId = @Id", conn))
        {
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                model = new ProductFormViewModel
                {
                    ProductId = (int)reader["ProductId"],
                    CategoryId = (int)reader["CategoryId"],
                    Name = reader["Name"].ToString()!,
                    Description = reader["Description"] == DBNull.Value ? "" : reader["Description"].ToString()!,
                    Price = (decimal)reader["Price"],
                    StockQuantity = (int)reader["StockQuantity"]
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
        if (!IsAdmin()) return DenyNonAdmin();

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
        if (!IsAdmin()) return DenyNonAdmin();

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
        if (!IsAdmin()) return DenyNonAdmin();

        var orders = new List<Order>();
        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using (var cmd = new SqlCommand(@"SELECT o.*, u.FullName
                                          FROM dbo.Orders o
                                          INNER JOIN dbo.AppUser u ON o.UserId = u.UserId
                                          ORDER BY o.OrderDate DESC", conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                orders.Add(new Order
                {
                    OrderId = (int)reader["OrderId"],
                    UserId = (int)reader["UserId"],
                    CustomerName = reader["FullName"].ToString()!,
                    OrderDate = (DateTime)reader["OrderDate"],
                    TotalAmount = (decimal)reader["TotalAmount"],
                    Status = reader["Status"].ToString()!
                });
            }
        }

        foreach (var order in orders)
        {
            using var itemCmd = new SqlCommand("SELECT * FROM dbo.OrderItem WHERE OrderId = @OrderId", conn);
            itemCmd.Parameters.AddWithValue("@OrderId", order.OrderId);
            using var reader = itemCmd.ExecuteReader();
            while (reader.Read())
            {
                order.Items.Add(new OrderItem
                {
                    OrderItemId = (int)reader["OrderItemId"],
                    OrderId = (int)reader["OrderId"],
                    ProductId = (int)reader["ProductId"],
                    Quantity = (int)reader["Quantity"],
                    UnitPrice = (decimal)reader["UnitPrice"]
                });
            }
        }

        return View(orders);
    }

    public IActionResult LowStock(int threshold = 5)
    {
        if (!IsAdmin()) return DenyNonAdmin();

        ViewBag.Threshold = threshold;
        using var conn = new SqlConnection(_connStr);
        conn.Open();

        return View(GetLowStockList(conn, threshold));
    }

    // Business Feature 2: Low-Stock Report using stored procedure usp_GetLowStockProducts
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
                ProductId = (int)reader["ProductId"],
                CategoryId = (int)reader["CategoryId"],
                Name = reader["Name"].ToString()!,
                Description = reader["Description"] == DBNull.Value ? "" : reader["Description"].ToString()!,
                Price = (decimal)reader["Price"],
                StockQuantity = (int)reader["StockQuantity"],
                ImagePath = reader["ImagePath"] == DBNull.Value ? "" : reader["ImagePath"].ToString()!
            });
        }

        return list;
    }

    private List<Category> GetCategories()
    {
        var categories = new List<Category>();
        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using var cmd = new SqlCommand("SELECT * FROM dbo.Category ORDER BY CategoryId", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            categories.Add(new Category
            {
                CategoryId = (int)reader["CategoryId"],
                Name = reader["Name"].ToString()!
            });
        }

        return categories;
    }
}
