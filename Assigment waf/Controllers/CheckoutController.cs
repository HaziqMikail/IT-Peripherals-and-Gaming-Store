using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class CheckoutController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Confirmation()
    {
        return View();
    }
}
