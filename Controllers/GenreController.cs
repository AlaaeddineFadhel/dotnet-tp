using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP1.Models;

namespace TP1.Controllers;

public class GenreController : Controller
{
    private readonly ApplicationDBContext _context;  
    public GenreController(ApplicationDBContext context) => _context = context;

    public async Task<ActionResult> Index()
    {
        return View(await _context.Genres.AsNoTracking().ToListAsync());
    }
    [HttpGet]
    public ActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid) return View(genre);
        _context.Genres.Add(genre);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
