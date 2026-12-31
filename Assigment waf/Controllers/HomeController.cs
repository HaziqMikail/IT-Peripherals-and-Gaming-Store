using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var featured = Product.All.Take(6).ToList();
        ViewBag.Categories = Category.All;
        return View(featured);
    }

    public IActionResult Error()
    {
        return View("~/Views/Shared/Error.cshtml");
    }
}
