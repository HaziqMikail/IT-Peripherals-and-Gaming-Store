using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

// Displays the home page with featured products and categories
public class HomeController : Controller
{
    private readonly string _connStr;

    public HomeController(IConfiguration config)
    {
        _connStr = config.GetConnectionString("Gearhub")!;
    }

    public IActionResult Index()
    {
        var featured = new List<Product>();
        var categories = new List<Category>();

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        // Load top 6 featured products
        using (var cmd = new SqlCommand("SELECT TOP 6 * FROM dbo.Product ORDER BY ProductId", conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                featured.Add(new Product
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
        }

        // Load all categories
        using (var cmd = new SqlCommand("SELECT * FROM dbo.Category ORDER BY CategoryId", conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                categories.Add(new Category
                {
                    CategoryId = (int)reader["CategoryId"],
                    Name = reader["Name"].ToString()!
                });
            }
        }

        ViewBag.Categories = categories;
        return View(featured);
    }

    public IActionResult Error()
    {
        return View("~/Views/Shared/Error.cshtml");
    }
}
