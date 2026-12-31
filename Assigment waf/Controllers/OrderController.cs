using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class OrderController : Controller
{
    public IActionResult History()
    {
        return View();
    }
}
