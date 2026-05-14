using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SportShoesApp.ConsoleUI;
using SportShoesApp.Data;
using SportShoesApp.DTOs;
using SportShoesApp.Repositories;
using SportShoesApp.Repositories.Interfaces;
using SportShoesApp.Services;
using SportShoesApp.Services.Interfaces;
using SportShoesApp.Validators;

// ── Dependency Injection setup ────────────────────────────────────────────────
var services = new ServiceCollection();

// EF Core – cambiar la cadena de conexión según tu entorno
services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer("Server=MIRANDA;Database=ShoesDb2026;Trusted_Connection=True;TrustServerCertificate=True;"));
// Repositories & UoW
services.AddScoped<IUnitOfWork, UnitOfWork>();

// Validators
services.AddScoped<IValidator<CreateBrandDto>, CreateBrandValidator>();
services.AddScoped<IValidator<UpdateBrandDto>, UpdateBrandValidator>();
services.AddScoped<IValidator<CreateSportDto>, CreateSportValidator>();
services.AddScoped<IValidator<UpdateSportDto>, UpdateSportValidator>();
services.AddScoped<IValidator<UpdateSizeDto>, UpdateSizeValidator>();
services.AddScoped<IValidator<CreateShoeDto>, CreateShoeValidator>();
services.AddScoped<IValidator<UpdateShoeDto>, UpdateShoeValidator>();

// Services
services.AddScoped<IBrandService, BrandService>();
services.AddScoped<ISportService, SportService>();
services.AddScoped<ISizeService, SizeService>();
services.AddScoped<IShoeService, ShoeService>();

// Menus
services.AddScoped<BrandMenu>();
services.AddScoped<SportMenu>();
services.AddScoped<SizeMenu>();
services.AddScoped<ShoeMenu>();
services.AddScoped<ReportsMenu>();

var provider = services.BuildServiceProvider();

// ── Main loop ─────────────────────────────────────────────────────────────────
var brandMenu   = provider.GetRequiredService<BrandMenu>();
var sportMenu   = provider.GetRequiredService<SportMenu>();
var sizeMenu    = provider.GetRequiredService<SizeMenu>();
var shoeMenu    = provider.GetRequiredService<ShoeMenu>();
var reportsMenu = provider.GetRequiredService<ReportsMenu>();

bool exit = false;
while (!exit)
{
    Console.Clear();
    Console.WriteLine("SISTEMA DE GESTION DE ZAPATILLAS");
    Console.WriteLine("1 - Marcas");
    Console.WriteLine("2 - Deportes");
    Console.WriteLine("3 - Talles");
    Console.WriteLine("4 - Zapatillas");
    Console.WriteLine("5 - Reportes");
    Console.WriteLine("0 - Salir");
    Console.Write("\nOpcion: ");
    switch (Console.ReadLine())
    {
        case "1": await brandMenu.RunAsync(); break;
        case "2": await sportMenu.RunAsync(); break;
        case "3": await sizeMenu.RunAsync(); break;
        case "4": await shoeMenu.RunAsync(); break;
        case "5": await reportsMenu.RunAsync(); break;
        case "0": exit = true; break;
        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Opción inválida.");
            Console.ResetColor();
            Console.ReadKey();
            break;
    }
}

Console.WriteLine("\n¡Hasta luego!");
