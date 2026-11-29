using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineClub.Models;
using System.Security.Claims;
using CineClub.ViewModels;

namespace CineClub.Controllers;

[Authorize]                                    // every action requires login
public class ReviewController : Controller
{
    public const int CriticReviewCount = 10;      // number of reviews needed to become a critic
    private readonly CineClubDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public ReviewController(CineClubDbContext context, UserManager<IdentityUser> userManager,
                            SignInManager<IdentityUser> signInManager)
    {
        _context = context;
        _userManager = userManager;
        _signInManager = signInManager;
    }
    
    /*
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int movieId, int rating, string? comment)
    {
        var userId = _userManager.GetUserId(User);     // get user from the login cookie

        if (rating < 1 || rating > 5)
        {
            TempData["Error"] = "Rating must be between 1 and 5.";
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }

        // one review per user per movie
        bool alreadyReviewed = await _context.Reviews.AnyAsync(r => r.MovieId == movieId && r.UserId == userId);
        if (alreadyReviewed)
        {
            TempData["Error"] = "You have already reviewed this movie.";
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }

        _context.Reviews.Add(new Review
        {
            MovieId = movieId,
            UserId = userId,
            Rating = rating,
            Comment = comment,
            ReviewDate = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        TempData["Message"] = "Your review was added.";

        // become a critic after enough reviews
        int reviewCount = await _context.Reviews.CountAsync(r => r.UserId == userId);
        if (reviewCount >= CriticReviewCount && !User.HasClaim("Critic", "true"))
        {
            var user = await _userManager.GetUserAsync(User);
            await _userManager.AddClaimAsync(user!, new Claim("Critic", "true"));   // saved in AspNetUserClaims
            await _signInManager.RefreshSignInAsync(user!);                         // new cookie with the claim

            TempData["Message"] = "Your review was added. You are now a critic!";
        }

        return RedirectToAction("Details", "Movie", new { id = movieId });
    }*/

    [Authorize(Policy = "CriticOnly")]
    public async Task<IActionResult> Critics()
    {
        var userId = _userManager.GetUserId(User);
        var myReviews = _context.Reviews.Where(r => r.UserId == userId);

        var model = new CriticStatsViewModel
        {
            ReviewCount    = await myReviews.CountAsync(),
            MyAverage      = await myReviews.AverageAsync(r => r.Rating),
            OverallAverage = await _context.Reviews.AverageAsync(r => r.Rating),

            // my ratings per genre: review -> movie -> genres
            Genres = await myReviews
                .SelectMany(r => r.Movie!.Genres, (r, g) => new { g.Name, r.Rating })
                .GroupBy(x => x.Name)
                .Select(grp => new GenreStat
                {
                    Genre = grp.Key,
                    Count = grp.Count(),
                    Average = grp.Average(x => x.Rating)
                })
                .OrderByDescending(s => s.Average)
                .ToListAsync()
        };

        return View(model);
    }

    // owner or Admin can edit or delete a review; others cannot
    private bool CanModify(Review review) 
            => review.UserId == _userManager.GetUserId(User) || User.IsInRole("Admin");

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var review = await _context.Reviews
                                    .Include(r => r.Movie)
                                    .FirstOrDefaultAsync(r => r.Id == id);
        
        if (review == null) 
            return NotFound();         // 404 -> NotFound page

        if (!CanModify(review)) 
            return Forbid();          // 403 -> AccessDenied page

        return View(review);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, int rating, string? comment)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null) 
            return NotFound();
        if (!CanModify(review)) 
            return Forbid();          // check again: the URL can be typed by hand

        review.Rating = rating;
        review.Comment = comment;
        review.UpdatedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        TempData["Message"] = "Your review was updated.";
        return RedirectToAction("Details", "Movie", new { id = review.MovieId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null) 
            return NotFound();
        if (!CanModify(review)) 
            return Forbid();

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        TempData["Message"] = "The review was deleted.";
        return RedirectToAction("Details", "Movie", new { id = review.MovieId });
    }
}