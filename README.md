# SportShoesApp – Guía de puesta en marcha

## 1. Requisitos
- .NET 8 SDK
- SQL Server (local o remoto)
- Visual Studio 2022 o VS Code

## 2. Base de datos
Ejecutar el script `SportShoes.sql` en SQL Server Management Studio para crear la base `ShoesDb2026` con los datos de prueba.

## 3. Cadena de conexión
Abrir `Program.cs` y ajustar la línea:
```csharp
options.UseSqlServer("Server=localhost;Database=ShoesDb2026;Trusted_Connection=True;TrustServerCertificate=True;");
```
Reemplazar `localhost` por el nombre de tu instancia si es necesario (ej: `.\SQLEXPRESS`).

## 4. Migraciones
El proyecto usa la base de datos ya creada por el SQL script.  
Si preferís que EF Core cree la base desde cero:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 5. Ejecutar
```bash
dotnet run
```

---

## Arquitectura

```
SportShoesApp/
├── Entities/          → Brand, Sport, Size, Genre, Shoe, ShoeSize
├── Data/              → AppDbContext (Fluent API)
├── Common/            → Result / Result<T> (Result Pattern)
├── DTOs/              → Dtos.cs  (Create/Update/Read DTOs por entidad)
├── Validators/        → FluentValidation por DTO
├── Repositories/
│   ├── Interfaces/    → IGenericRepository, IBrandRepository… IUnitOfWork
│   ├── GenericRepository.cs
│   ├── Repositories.cs     → Brand/Sport/Size/Shoe repos
│   └── UnitOfWork.cs
├── Services/
│   ├── Interfaces/    → IBrandService, ISportService…
│   ├── BrandSportService.cs
│   └── SizeShoeService.cs
├── ConsoleUI/
│   └── Menus.cs       → BrandMenu, SportMenu, SizeMenu, ShoeMenu, ReportsMenu
└── Program.cs         → DI container + menú principal
```

## Patrones implementados
| Patrón | Dónde |
|--------|-------|
| Repository | `Repositories/` |
| Unit of Work | `UnitOfWork.cs` |
| Result Pattern | `Common/Result.cs` |
| DTOs | `DTOs/Dtos.cs` |
| FluentValidation | `Validators/Validators.cs` |
| Soft Delete | `Active = false` en Brand/Sport/Shoe |
| AsNoTracking | Todas las consultas de lectura |
| Include | GetAllWithDetails / GetByIdWithDetails |
| Layered Architecture | Entities → Data → Repositories → Services → ConsoleUI |
