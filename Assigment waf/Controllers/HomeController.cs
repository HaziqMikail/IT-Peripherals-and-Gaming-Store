using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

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

        using (var cmd = new SqlCommand("SELECT TOP 6 ProductId, CategoryId, Name, ISNULL(Description, ''), Price, StockQuantity, ISNULL(ImagePath, '') FROM dbo.Product ORDER BY ProductId", conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                featured.Add(new Product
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
        }

        using (var cmd = new SqlCommand("SELECT CategoryId, Name FROM dbo.Category ORDER BY CategoryId", conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                categories.Add(new Category
                {
                    CategoryId = reader.GetInt32(0),
                    Name = reader.GetString(1)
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
