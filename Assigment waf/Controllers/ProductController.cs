using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

public class ProductController : Controller
{
    private readonly string _connStr;

    public ProductController(IConfiguration config)
    {
        _connStr = config.GetConnectionString("Gearhub")!;
    }

    public IActionResult Index(string? search, int? categoryId, decimal? minPrice, decimal? maxPrice, string? sort)
    {
        var products = new List<Product>();
        var categories = new List<Category>();

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        var sql = @"SELECT ProductId, CategoryId, Name, ISNULL(Description, ''), Price, StockQuantity, ISNULL(ImagePath, '')
                    FROM dbo.Product
                    WHERE 1=1";

        using var cmd = new SqlCommand();
        cmd.Connection = conn;

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND (Name LIKE @Search OR Description LIKE @Search)";
            cmd.Parameters.AddWithValue("@Search", $"%{search.Trim()}%");
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            sql += " AND CategoryId = @CategoryId";
            cmd.Parameters.AddWithValue("@CategoryId", categoryId.Value);
        }

        if (minPrice.HasValue)
        {
            sql += " AND Price >= @MinPrice";
            cmd.Parameters.AddWithValue("@MinPrice", minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            sql += " AND Price <= @MaxPrice";
            cmd.Parameters.AddWithValue("@MaxPrice", maxPrice.Value);
        }

        sql += sort switch
        {
            "price_asc" => " ORDER BY Price ASC",
            "price_desc" => " ORDER BY Price DESC",
            _ => " ORDER BY Name ASC"
        };

        cmd.CommandText = sql;
        using (var reader = cmd.ExecuteReader())
        {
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
        }

        using (var catCmd = new SqlCommand("SELECT CategoryId, Name FROM dbo.Category ORDER BY CategoryId", conn))
        using (var reader = catCmd.ExecuteReader())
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
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.Sort = sort;

        return View(products);
    }

    public IActionResult Details(int id)
    {
        Product? product = null;

        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using var cmd = new SqlCommand("SELECT ProductId, CategoryId, Name, ISNULL(Description, ''), Price, StockQuantity, ISNULL(ImagePath, '') FROM dbo.Product WHERE ProductId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            product = new Product
            {
                ProductId = reader.GetInt32(0),
                CategoryId = reader.GetInt32(1),
                Name = reader.GetString(2),
                Description = reader.GetString(3),
                Price = reader.GetDecimal(4),
                StockQuantity = reader.GetInt32(5),
                ImagePath = reader.GetString(6)
            };
        }

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
}
