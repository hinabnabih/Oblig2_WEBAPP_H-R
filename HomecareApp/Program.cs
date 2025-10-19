using Microsoft.EntityFrameworkCore;
using HomecareApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Register DbContext
builder.Services.AddDbContext<HomecareDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration["ConnectionStrings:HomecareDbContextConnection"]);
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.MapDefaultControllerRoute();

// Seed the database
DBInit.Seed(app);

app.Run();