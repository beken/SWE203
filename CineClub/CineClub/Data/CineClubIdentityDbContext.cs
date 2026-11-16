using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
public class CineClubIdentityDbContext : IdentityDbContext
{
    public CineClubIdentityDbContext(DbContextOptions<CineClubIdentityDbContext> options): base(options)
    {
    }
}
