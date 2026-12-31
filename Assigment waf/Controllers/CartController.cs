using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class CartController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
