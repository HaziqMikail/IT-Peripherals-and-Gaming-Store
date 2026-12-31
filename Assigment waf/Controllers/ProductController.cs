using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class ProductController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Details(int id)
    {
        return View();
    }
}
