using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
