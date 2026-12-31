using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class ProductController : Controller
{
    public IActionResult Index(string? search, int? categoryId, decimal? minPrice, decimal? maxPrice, string? sort)
    {
        var products = Product.All.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            products = products.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                                        || p.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            products = products.Where(p => p.CategoryId == categoryId.Value);
        }

        if (minPrice.HasValue)
        {
            products = products.Where(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            products = products.Where(p => p.Price <= maxPrice.Value);
        }

        products = sort switch
        {
            "price_asc" => products.OrderBy(p => p.Price),
            "price_desc" => products.OrderByDescending(p => p.Price),
            _ => products.OrderBy(p => p.Name)
        };

        ViewBag.Categories = Category.All;
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.Sort = sort;

        return View(products.ToList());
    }

    public IActionResult Details(int id)
    {
        var product = Product.All.FirstOrDefault(p => p.ProductId == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
}
