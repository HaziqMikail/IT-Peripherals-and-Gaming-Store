using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

[Authorize(Roles = "Admin")]
public class AdminOrderController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult LowStock()
    {
        return View();
    }
}
