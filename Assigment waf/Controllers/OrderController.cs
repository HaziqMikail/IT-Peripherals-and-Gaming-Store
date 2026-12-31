using Assigment_waf.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assigment_waf.Controllers;

public class OrderController : Controller
{
    public IActionResult History()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            TempData["Error"] = "Please log in to view your order history.";
            return RedirectToAction("Login", "Account");
        }

        var orders = Order.All
            .Where(o => o.UserId == userId.Value)
            .OrderByDescending(o => o.OrderDate)
            .ToList();

        return View(orders);
    }
}
