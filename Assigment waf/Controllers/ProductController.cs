using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Assigment_waf.Controllers;

// Handles product catalogue filtering, sorting, and details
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

        // Build filter query
        string sql = "SELECT * FROM dbo.Product WHERE 1=1";
        using var cmd = new SqlCommand();
        cmd.Connection = conn;

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND (Name LIKE @Search OR Description LIKE @Search)";
            cmd.Parameters.AddWithValue("@Search", "%" + search.Trim() + "%");
        }
        if (categoryId > 0)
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

        using (var catCmd = new SqlCommand("SELECT * FROM dbo.Category ORDER BY CategoryId", conn))
        using (var reader = catCmd.ExecuteReader())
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
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.Sort = sort;

        return View(products);
    }

    public IActionResult Details(int id)
    {
        using var conn = new SqlConnection(_connStr);
        conn.Open();

        using var cmd = new SqlCommand("SELECT * FROM dbo.Product WHERE ProductId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
        {
            return NotFound();
        }

        var product = new Product
        {
            ProductId = (int)reader["ProductId"],
            CategoryId = (int)reader["CategoryId"],
            Name = reader["Name"].ToString()!,
            Description = reader["Description"] == DBNull.Value ? "" : reader["Description"].ToString()!,
            Price = (decimal)reader["Price"],
            StockQuantity = (int)reader["StockQuantity"],
            ImagePath = reader["ImagePath"] == DBNull.Value ? "" : reader["ImagePath"].ToString()!
        };

        return View(product);
    }
}
