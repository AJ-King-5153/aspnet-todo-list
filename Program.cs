// Program.cs
// This is the entry point of the application, where everything starts

using Microsoft.EntityFrameworkCore;
using TodoList.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container (Dependency Injection setup)

// Register MVC controllers and views
builder.Services.AddControllersWithViews();

// Register the database context with SQLite
// The database file will be created in the app directory
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=todolist.db"));

var app = builder.Build();

// Create the database if it doesn't exist
// This is a simple way to handle migrations for a beginner project
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated(); // Creates tables based on your models
}

// Configure the HTTP request pipeline

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Serve CSS, JS, images from wwwroot folder

app.UseRouting();

app.UseAuthorization();

// Set up routing pattern: {controller=Home}/{action=Index}/{id?}
// Default route goes to HomeController.Index()
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run(); // Start the application
