using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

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
    public async Task<IActionResult> Index()
    {
        var customers = await _context.Customers
            .AsNoTracking()
            .Include(c => c.MembershipType)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(customers);
    }


}