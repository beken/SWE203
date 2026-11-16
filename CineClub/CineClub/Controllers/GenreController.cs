using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CineClub.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace CineClub.Controllers;

[Authorize(Roles = "Admin")]
public class GenreController:Controller
{
    private readonly CineClubDbContext _context;

    public GenreController(CineClubDbContext context)
    {
        _context = context;
    }

   [AllowAnonymous]
     public IActionResult Index()
    {
        //return View();
        return RedirectToAction("List");
    }

    [AllowAnonymous]
    public IActionResult List()
    {
        var genres = _context.Genres.ToList();

        return View(genres);
    }

    [ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    { 
        var genre = _context.Genres.Find(id);

        // bool moviesExist = _context.Movies.Any(m => m.GenreId == id);
        // if(moviesExist)
        // {
        //     TempData["ErrorMessage"] = "Cannot delete genre because there are movies associated with it.";
        //     return RedirectToAction("List");
        // }

        _context.Genres.Remove(genre);
        _context.SaveChanges();
        return RedirectToAction("List");
    }
}