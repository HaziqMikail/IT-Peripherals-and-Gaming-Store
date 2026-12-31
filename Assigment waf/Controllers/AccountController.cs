using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class AccountController : Controller
{
    public IActionResult Register()
    {
        return View();
    }

    public IActionResult Login()
    {
        return View();
    }
}
