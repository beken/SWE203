using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CineClub.Data;
using CineClub.Services;
using CineClub.Middleware;
using CineClub.Hubs;
using CineClub.Filters;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog replaces the built-in logger. Its settings (levels, console, daily log files) come from the "Serilog" section in appsettings.json
builder.Host.UseSerilog((context, config) => config.ReadFrom.Configuration(context.Configuration));

// Add services to the container.
// Global filter: ActivityLogFilter runs around every controller action (MVC pages and API)
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ActivityLogFilter>();
});

builder.Services.AddDbContext<CineClubDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("CineClubDbContext")));

builder.Services.AddDbContext<CineClubIdentityDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("IdentityDbConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<CineClubIdentityDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{   
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
});

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 1; 
    options.Password.RequiredUniqueChars = 0;
});

builder.Services.AddTransient<EmailSender>();
builder.Services.AddHttpContextAccessor();          // lets services read the current user
builder.Services.AddScoped<UserHelperService>();    
builder.Services.AddSingleton<ViewerCounter>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));             // role-based
    options.AddPolicy("CriticOnly", p => p.RequireClaim("Critic", "true"));  // claim-based
});

builder.Services.AddSignalR(); 

var app = builder.Build();

// First in the pipeline: every request passes through it, and it runs last on the way back (final status code, total time)
app.UseMiddleware<RequestLoggingMiddleware>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Conventional route for genre pages: /genre/Drama -> GenreController.Movies(name: "Drama")
// It must come before "default", because routes are tried in this order
app.MapControllerRoute(
    name: "genre",
    pattern: "genre/{name}",
    defaults: new { controller = "Genre", action = "Movies" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapHub<LiveBoardHub>("/liveboardhub"); 
app.MapHub<ReviewsHub>("/reviewsHub");
app.MapHub<NotificationHub>("/notificationHub");

SeedIdentityData.EnsurePopulated(app);   // users first
SeedCineClubData.EnsurePopulated(app);   // then movies and reviews

app.Run();
