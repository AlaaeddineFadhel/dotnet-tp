using System.Collections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP1.Models;
using TP1.Service;
using TP1.VM;
using X.PagedList;
namespace TP1.Controllers;
using X.PagedList;
using X.PagedList.Extensions;

public class MovieController : Controller
{
    private readonly ApplicationDBContext _db;
    private readonly RentalDBContext _rentalDB;

    public MovieController(ApplicationDBContext db , RentalDBContext rentalDB)
    {
        _db = db;
        _rentalDB = rentalDB;
    }



    [Route("/movies")]
    public async Task<IActionResult> Index(
        bool next = false,
        bool precedent = false,
        int page = 0)
    {
        // Navigate between pages
        if (next)
            page++;

        if (precedent)
            page--;

        page = Math.Max(0, page);

        int pageSize = 5;

        var movies = _db.Movies
            .Include(m => m.Genre)
            .AsNoTracking()
            .OrderBy(m => m.Id)
            .ToPagedList(page + 1, pageSize);

        ViewBag.Page = movies.PageNumber - 1;
        ViewBag.PageCount = movies.PageCount;

        return View(movies);
    }

    [Route("/movies/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        Movie? movie = await _db.Movies
            .AsNoTracking()
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        return View(movie);
    }

    [Route("/movies/create")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Genres = new SelectList(
            await _db.Genres.ToListAsync(),
            "Id",
            "Name"
        );

        return View();
    }

    [Route("/movies/create")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Genres = new SelectList(
                await _db.Genres.ToListAsync(),
                "Id",
                "Name"
            );

            return View(movie);
        }

        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }


    [HttpGet("/movies/edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        Movie movie = await _db.Movies.FindAsync(id);
        ViewBag.Genres = new SelectList(
            await _db.Genres.ToListAsync(),
            "Id",
            "Name"
        );

        if (movie == null)
            return RedirectToAction(nameof(Index));
        return View(movie);
    }

    [HttpPost("/movies/edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        Movie oldMovie = _db.Movies.Find(id);
        if (oldMovie == null)
        {
            return RedirectToAction(nameof(Index));


        }

        oldMovie.Name = movie.Name;
        oldMovie.GenreId = movie.GenreId;
        oldMovie.Genre = movie.Genre;
        _db.Movies.Update(oldMovie);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }

    [HttpGet("/movies/delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        Movie movie = await _db.Movies.FindAsync(id);
        if (movie == null)
        {
            return RedirectToAction(nameof(Index));
        }

        return View(movie);

    }

    [HttpPost("/movies/delete/{id:int}")]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Delete(int id, bool confirm)
    {
        if (!confirm)
            return RedirectToAction(nameof(Index));

        var movie = await _db.Movies.FindAsync(id);

        if (movie == null)
            return NotFound();

        _db.Movies.Remove(movie);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    
    [AutoValidateAntiforgeryToken]
    [HttpPost("/movies/rent/{id:int}")]
    public async Task<IActionResult> Rent(int id)
    {
        Movie? movie = await _db.Movies.FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)

            return RedirectToAction(nameof(Index));

        if (movie.IsAvailable == false)
        {
            TempData["Error"] = "Ce Film n'est pas eligible pour la location";
            return RedirectToAction(nameof(Details), new { id });


        }
        RentalService renService = new RentalService(_db,_rentalDB);
        await renService.add_rental(movie);
        TempData["Success"] = "Location effectuée avec succès !";
        return  RedirectToAction(nameof(Details), new { id });




    }







}



