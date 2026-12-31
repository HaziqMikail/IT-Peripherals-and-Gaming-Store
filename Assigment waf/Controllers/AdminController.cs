using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class AdminController : Controller
{
    private bool IsAdmin() => HttpContext.Session.GetString("UserRole") == "Admin";

    public IActionResult Products()
    {
        if (!IsAdmin())
        {
            TempData["Error"] = "Admin access required.";
            return RedirectToAction("Login", "Account");
        }

        return View(Product.All.OrderBy(p => p.ProductId).ToList());
    }

    [HttpGet]
    public IActionResult CreateProduct()
    {
        if (!IsAdmin())
        {
            TempData["Error"] = "Admin access required.";
            return RedirectToAction("Login", "Account");
        }

        ViewBag.Categories = Category.All;
        return View("ProductForm", new ProductFormViewModel());
    }

    [HttpPost]
    public IActionResult CreateProduct(ProductFormViewModel model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = Category.All;
            return View("ProductForm", model);
        }

        int nextId = Product.All.Any() ? Product.All.Max(p => p.ProductId) + 1 : 1;
        Product.All.Add(new Product
        {
            ProductId = nextId,
            CategoryId = model.CategoryId,
            Name = model.Name,
            Description = model.Description,
            Price = model.Price,
            StockQuantity = model.StockQuantity
        });

        TempData["Success"] = "Product created.";
        return RedirectToAction("Products");
    }

    [HttpGet]
    public IActionResult EditProduct(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var product = Product.All.FirstOrDefault(p => p.ProductId == id);
        if (product == null) return NotFound();

        ViewBag.Categories = Category.All;
        return View("ProductForm", new ProductFormViewModel
        {
            ProductId = product.ProductId,
            CategoryId = product.CategoryId,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity
        });
    }

    [HttpPost]
    public IActionResult EditProduct(ProductFormViewModel model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = Category.All;
            return View("ProductForm", model);
        }

        var product = Product.All.FirstOrDefault(p => p.ProductId == model.ProductId);
        if (product == null) return NotFound();

        product.CategoryId = model.CategoryId;
        product.Name = model.Name;
        product.Description = model.Description;
        product.Price = model.Price;
        product.StockQuantity = model.StockQuantity;

        TempData["Success"] = "Product updated.";
        return RedirectToAction("Products");
    }

    [HttpPost]
    public IActionResult DeleteProduct(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        Product.All.RemoveAll(p => p.ProductId == id);
        TempData["Success"] = "Product deleted.";
        return RedirectToAction("Products");
    }

    public IActionResult Orders()
    {
        if (!IsAdmin())
        {
            TempData["Error"] = "Admin access required.";
            return RedirectToAction("Login", "Account");
        }

        return View(Order.All.OrderByDescending(o => o.OrderDate).ToList());
    }

    public IActionResult LowStock(int threshold = 5)
    {
        if (!IsAdmin())
        {
            TempData["Error"] = "Admin access required.";
            return RedirectToAction("Login", "Account");
        }

        ViewBag.Threshold = threshold;
        var lowStock = Product.All.Where(p => p.StockQuantity <= threshold).OrderBy(p => p.StockQuantity).ToList();
        return View(lowStock);
    }
}
