using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineClub.Dtos;
using CineClub.Models;
using CineClub.Services;
using Microsoft.AspNetCore.SignalR;
using CineClub.Hubs;
using CineClub.Helpers;

namespace CineClub.Controllers.Api;

[ApiController]
[Route("api/movies/{movieId:int}/reviews")]
public class ReviewsApiController : ControllerBase
{
    private readonly CineClubDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserHelperService _userHelper;
    private readonly ILogger<ReviewsApiController> _logger;
    private readonly IHubContext<ReviewsHub> _reviewsHub;
    private readonly IHubContext<NotificationHub> _notifications;
    public ReviewsApiController(CineClubDbContext context, UserManager<IdentityUser> userManager,
                                SignInManager<IdentityUser> signInManager, UserHelperService userHelper,
                                ILogger<ReviewsApiController> logger, IHubContext<ReviewsHub> reviewsHub,
                                IHubContext<NotificationHub> notifications)
    {
        _context = context;
        _userManager = userManager;
        _signInManager = signInManager;
        _userHelper = userHelper;
        _logger = logger;
        _reviewsHub = reviewsHub;
        _notifications = notifications;
    }

    // GET: /api/movies/5/reviews
    [HttpGet]
    public async Task<IActionResult> GetAll(int movieId)
    {
        if (!await _context.Movies.AnyAsync(m => m.Id == movieId))
            return NotFound();                                              // 404

        var reviews = await _context.Reviews
            .Where(r => r.MovieId == movieId)
            .OrderByDescending(r => r.ReviewDate)
            .ToListAsync();

        var result = new List<ReviewDto>();
        foreach (var r in reviews)
            result.Add(await ToDtoAsync(r));

        return Ok(result);                                                  // 200
    }

    // POST: /api/movies/5/reviews
    [HttpPost]
    [Authorize]                                                             // not logged in -> 401
    [ValidateAntiForgeryToken]        
    public async Task<IActionResult> Create(int movieId, CreateReviewDto dto)
    {                                                                       // invalid dto -> 400 ([ApiController])
        if (!await _context.Movies.AnyAsync(m => m.Id == movieId))
            return NotFound();                                              // 404

        var userId = _userManager.GetUserId(User);

        // one review per user per movie
        if (await _context.Reviews.AnyAsync(r => r.MovieId == movieId && r.UserId == userId))
        {
            _logger.LogWarning("User {UserId} tried to review movie {MovieId} twice", userId, movieId);
            return Problem(title: "You have already reviewed this movie.",
                           statusCode: StatusCodes.Status409Conflict);      // 409
        }

        var review = new Review
        {
            MovieId = movieId,
            UserId = userId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            ReviewDate = DateTime.UtcNow
        };
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User {UserId} reviewed movie {MovieId} ({Rating}/5)",
                               userId, movieId, dto.Rating);

        // become a critic after enough reviews (moved from ReviewController.Create)
        int reviewCount = await _context.Reviews.CountAsync(r => r.UserId == userId);
        if (reviewCount >= ReviewController.CriticReviewCount && !User.HasClaim("Critic", "true"))
        {
            var user = await _userManager.GetUserAsync(User);
            await _userManager.AddClaimAsync(user!, new Claim("Critic", "true"));
            await _signInManager.RefreshSignInAsync(user!);                 // new cookie in the response
        }

        var result = await ToDtoAsync(review);


        // send the new review to everyone watching this movie
        await _reviewsHub.Clients.Group($"movie-{movieId}").SendAsync("ReceiveReview", result);


        // notify the other users who reviewed this movie
        var otherUserIds = await _context.Reviews
            .Where(r => r.MovieId == movieId && r.UserId != userId)
            .Select(r => r.UserId!)
            .ToListAsync();

        var movie = await _context.Movies
            .Where(m => m.Id == movieId)
            .Select(m => new { m.Title, m.ReleaseYear })
            .FirstAsync();

        await _notifications.Clients.Users(otherUserIds).SendAsync("Notify",
            $"{User.Identity!.Name} also reviewed {movie.Title}",
            Url.Action("Details", "Movie", new { id = movieId, slug = SlugHelper.ToSlug(movie.Title, movie.ReleaseYear) }));



        return CreatedAtAction(nameof(GetAll), new { movieId }, result);    // 201
    }

    // Review -> ReviewDto (UserName comes from Identity.db, so no projection)
    private async Task<ReviewDto> ToDtoAsync(Review r) => new ReviewDto
    {
        Id = r.Id,
        Rating = r.Rating,
        Comment = r.Comment,
        ReviewDate = r.ReviewDate,
        UserName = await _userHelper.GetUserNameAsync(r.UserId)
    };
}