using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineClub.ViewModels;

namespace CineClub.Controllers;

[Authorize(Roles = "Admin")]                 
public class UserController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;   // Identity.db
    private readonly CineClubDbContext _context;               // CineClub.db

    public UserController(UserManager<IdentityUser> userManager, CineClubDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // review count per user from CineClub.db (UserId -> count)
        var reviewCounts = await _context.Reviews
            .Where(r => r.UserId != null)
            .GroupBy(r => r.UserId!)
            .ToDictionaryAsync(g => g.Key, g => g.Count());

        // users from Identity.db
        var users = await _userManager.Users
                        .OrderBy(u => u.UserName)
                        .ToListAsync();

        var model = new List<UserListViewModel>();
        foreach (var user in users)
        {
            model.Add(new UserListViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Roles = await _userManager.GetRolesAsync(user),
                ReviewCount = reviewCounts.GetValueOrDefault(user.Id)
            });
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        // an admin cannot delete their own account
        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["Error"] = "You cannot delete your own account.";
            return RedirectToAction("Index");
        }

        // 1) CineClub.db: delete the user's reviews (no FK, so no cascade)
        var reviews = _context.Reviews.Where(r => r.UserId == user.Id);
        _context.Reviews.RemoveRange(reviews);
        await _context.SaveChangesAsync();

        // 2) Identity.db: delete the user (AspNetUserRoles, Claims... are removed by Identity)
        await _userManager.DeleteAsync(user);

        TempData["Message"] = $"User {user.UserName} was deleted.";
        return RedirectToAction("Index");
    }
}