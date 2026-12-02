using Microsoft.EntityFrameworkCore;
using ProductReview.Data;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Services ----------

// MVC: controllers with views (ProductsController) and API controllers
// (Controllers/Api) are both registered by this single call.
builder.Services.AddControllersWithViews();

// Entity Framework Core with SQLite. The connection string is read from
// appsettings.json ("DefaultConnection" -> Data Source=productreview.db).
// AppDbContext can now be injected into any controller's constructor.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ---------- 2. Database ----------

// Creates productreview.db with the tables and the sample data (Data/SeedData.cs)
// if the file does not exist yet. No migrations are used in this project.
// To start again with fresh sample data, stop the app and delete productreview.db.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ---------- 3. Request pipeline ----------

if (!app.Environment.IsDevelopment())
{
    // In production, unhandled exceptions show a friendly error page.
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();

// Serves the files in wwwroot (css, js, lib).
app.MapStaticAssets();

// Conventional route for the MVC pages: /{controller}/{action}/{id?}
// The default page is Products/Index (the product list).
// API controllers do NOT use this route; they use [Route("api/...")] attributes.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
