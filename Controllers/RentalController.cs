using Microsoft.AspNetCore.Mvc;

namespace TP1.Controllers;

public class RentalController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}