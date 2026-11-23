using Microsoft.AspNetCore.Identity;

namespace CineClub.Services;

public class UserHelperService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserHelperService(UserManager<IdentityUser> userManager, IHttpContextAccessor httpContextAccessor)
    {
        _userManager = userManager;
        _httpContextAccessor = httpContextAccessor;
    }

    // UserId -> user name (Identity.db)
    public async Task<string> GetUserNameAsync(string? userId)
    {
        if (userId == null) return "unknown";
        var user = await _userManager.FindByIdAsync(userId);
        return user?.UserName ?? "deleted user";
    }

    // if the current user the owner of the review or Admin 
    public bool CanModify(string? userId)
    {
        var currentUser = _httpContextAccessor.HttpContext!.User;
        return userId == _userManager.GetUserId(currentUser) || currentUser.IsInRole("Admin");
    }
}