using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineClub.Controllers;

[Authorize]
public class LiveBoardController : Controller
{
    public IActionResult Index() => View();
}