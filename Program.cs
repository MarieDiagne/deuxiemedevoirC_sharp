using Microsoft.EntityFrameworkCore;
using Data;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

// On n'a plus besoin de spécifier la chaîne ici
builder.Services.AddDbContext<ApplicationDbContext>();

var app = builder.Build();

// Configure middleware
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Compte}/{action=Details}/{id?}"
);

app.Run();
