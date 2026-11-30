using Microsoft.AspNetCore.Mvc;
using TP1.Models;

namespace TP1.Controllers;

public class CustomerController : Controller
{
    private readonly RentalDBContext _context;
    public CustomerController(RentalDBContext context)
    {
        _context = context;
    }

    // GET
    public IActionResult Index()
    {
        return View();
    }
}