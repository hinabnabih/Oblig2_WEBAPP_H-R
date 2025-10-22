using Microsoft.EntityFrameworkCore;
using HomecareApp.Models;

var builder = WebApplication.CreateBuilder(args); //Forelesning

builder.Services.AddControllersWithViews(); //Forelesning

// Register DbContext
builder.Services.AddDbContext<HomecareDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration["ConnectionStrings:HomecareDbContextConnection"]);
});

var app = builder.Build(); //Forelesning

// Configure the HTTP request pipeline
//Forelesning
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}


app.UseStaticFiles();
app.MapDefaultControllerRoute(); //Forelesning

// Seed the database
DBInit.Seed(app);

app.Run(); //Forelesning