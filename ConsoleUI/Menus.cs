using SportShoesApp.DTOs;
using SportShoesApp.Services.Interfaces;

namespace SportShoesApp.ConsoleUI
{
    public static class ConsoleHelper
    {
        public static void ShowSuccess(string msg) { Console.WriteLine($"OK: {msg}"); }
        public static void ShowError(string msg) { Console.WriteLine($"Error: {msg}"); }
        public static void ShowTitle(string title) { Console.WriteLine($"\n--- {title} ---"); }
        public static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            return int.TryParse(Console.ReadLine(), out int val) ? val : 0;
        }
        public static decimal ReadDecimal(string prompt)
        {
            Console.Write(prompt);
            return decimal.TryParse(Console.ReadLine(), out decimal val) ? val : 0;
        }
        public static string ReadString(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }
        public static bool ReadBool(string prompt)
        {
            Console.Write($"{prompt} (s/n): ");
            return (Console.ReadLine() ?? "").Trim().ToLower() == "s";
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    public class BrandMenu
    {
        private readonly IBrandService _service;
        public BrandMenu(IBrandService service) { _service = service; }

        public async Task RunAsync()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.ShowTitle("MARCAS");
                Console.WriteLine("1 - Listar\n2 - Agregar\n3 - Editar\n4 - Eliminar\n0 - Volver");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1": await ListAsync(); break;
                    case "2": await AddAsync(); break;
                    case "3": await EditAsync(); break;
                    case "4": await DeleteAsync(); break;
                    case "0": back = true; break;
                    default: ConsoleHelper.ShowError("Opción inválida."); break;
                }
            }
        }

        private async Task ListAsync()
        {
            var result = await _service.GetAllAsync();
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            Console.WriteLine($"\n{"ID",-5} {"Nombre",-25} {"Activa",-8}");
            Console.WriteLine(new string('-', 40));
            foreach (var b in result.Value!)
                Console.WriteLine($"{b.BrandId,-5} {b.BrandName,-25} {(b.Active ? "Sí" : "No"),-8}");
        }

        private async Task AddAsync()
        {
            ConsoleHelper.ShowTitle("NUEVA MARCA");
            var dto = new CreateBrandDto
            {
                BrandName = ConsoleHelper.ReadString("Nombre: "),
                ImageUrl = ConsoleHelper.ReadString("URL imagen (enter para omitir): ")
            };
            if (string.IsNullOrWhiteSpace(dto.ImageUrl)) dto.ImageUrl = null;
            var result = await _service.AddAsync(dto);
            if (result.IsSuccess) ConsoleHelper.ShowSuccess("Marca agregada correctamente.");
            else ConsoleHelper.ShowError(result.Error!);
        }

        private async Task EditAsync()
        {
            int id = ConsoleHelper.ReadInt("ID de la marca a editar: ");
            var existing = await _service.GetByIdAsync(id);
            if (!existing.IsSuccess) { ConsoleHelper.ShowError(existing.Error!); return; }
            var dto = new UpdateBrandDto
            {
                BrandId = id,
                BrandName = ConsoleHelper.ReadString($"Nombre [{existing.Value!.BrandName}]: "),
                ImageUrl = ConsoleHelper.ReadString($"URL imagen [{existing.Value.ImageUrl}]: "),
                Active = ConsoleHelper.ReadBool("¿Activa?")
            };
            if (string.IsNullOrWhiteSpace(dto.BrandName)) dto.BrandName = existing.Value.BrandName;
            if (string.IsNullOrWhiteSpace(dto.ImageUrl)) dto.ImageUrl = existing.Value.ImageUrl;
            var result = await _service.UpdateAsync(dto);
            if (result.IsSuccess) ConsoleHelper.ShowSuccess("Marca actualizada.");
            else ConsoleHelper.ShowError(result.Error!);
        }

        private async Task DeleteAsync()
        {
            int id = ConsoleHelper.ReadInt("ID de la marca a eliminar: ");
            var result = await _service.DeleteAsync(id);
            if (result.IsSuccess) ConsoleHelper.ShowSuccess("Marca desactivada (soft delete).");
            else ConsoleHelper.ShowError(result.Error!);
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    public class SportMenu
    {
        private readonly ISportService _service;
        public SportMenu(ISportService service) { _service = service; }

        public async Task RunAsync()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.ShowTitle("DEPORTES");
                Console.WriteLine("1 - Listar\n2 - Agregar\n3 - Editar\n4 - Eliminar\n0 - Volver");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1": await ListAsync(); break;
                    case "2": await AddAsync(); break;
                    case "3": await EditAsync(); break;
                    case "4": await DeleteAsync(); break;
                    case "0": back = true; break;
                    default: ConsoleHelper.ShowError("Opción inválida."); break;
                }
            }
        }

        private async Task ListAsync()
        {
            var result = await _service.GetAllAsync();
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            Console.WriteLine($"\n{"ID",-5} {"Nombre",-25} {"Activo",-8}");
            Console.WriteLine(new string('-', 40));
            foreach (var s in result.Value!)
                Console.WriteLine($"{s.SportId,-5} {s.SportName,-25} {(s.Active ? "Sí" : "No"),-8}");
        }

        private async Task AddAsync()
        {
            var dto = new CreateSportDto { SportName = ConsoleHelper.ReadString("Nombre del deporte: ") };
            var result = await _service.AddAsync(dto);
            if (result.IsSuccess) ConsoleHelper.ShowSuccess("Deporte agregado.");
            else ConsoleHelper.ShowError(result.Error!);
        }

        private async Task EditAsync()
        {
            int id = ConsoleHelper.ReadInt("ID del deporte a editar: ");
            var existing = await _service.GetByIdAsync(id);
            if (!existing.IsSuccess) { ConsoleHelper.ShowError(existing.Error!); return; }
            var dto = new UpdateSportDto
            {
                SportId = id,
                SportName = ConsoleHelper.ReadString($"Nombre [{existing.Value!.SportName}]: "),
                Active = ConsoleHelper.ReadBool("¿Activo?")
            };
            if (string.IsNullOrWhiteSpace(dto.SportName)) dto.SportName = existing.Value.SportName;
            var result = await _service.UpdateAsync(dto);
            if (result.IsSuccess) ConsoleHelper.ShowSuccess("Deporte actualizado.");
            else ConsoleHelper.ShowError(result.Error!);
        }

        private async Task DeleteAsync()
        {
            int id = ConsoleHelper.ReadInt("ID del deporte a eliminar: ");
            var result = await _service.DeleteAsync(id);
            if (result.IsSuccess) ConsoleHelper.ShowSuccess("Deporte desactivado.");
            else ConsoleHelper.ShowError(result.Error!);
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    public class SizeMenu
    {
        private readonly ISizeService _service;
        public SizeMenu(ISizeService service) { _service = service; }

        public async Task RunAsync()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.ShowTitle("TALLES");
                Console.WriteLine("1 - Listar\n2 - Editar\n0 - Volver");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1": await ListAsync(); break;
                    case "2": await EditAsync(); break;
                    case "0": back = true; break;
                    default: ConsoleHelper.ShowError("Opción inválida."); break;
                }
            }
        }

        private async Task ListAsync()
        {
            var result = await _service.GetAllAsync();
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            Console.WriteLine($"\n{"ID",-5} {"Número",-10} {"Activo",-8}");
            Console.WriteLine(new string('-', 25));
            foreach (var s in result.Value!)
                Console.WriteLine($"{s.SizeId,-5} {s.SizeNumber,-10} {(s.Active ? "Sí" : "No"),-8}");
        }

        private async Task EditAsync()
        {
            int id = ConsoleHelper.ReadInt("ID del talle a editar: ");
            var existing = await _service.GetByIdAsync(id);
            if (!existing.IsSuccess) { ConsoleHelper.ShowError(existing.Error!); return; }
            var dto = new UpdateSizeDto
            {
                SizeId = id,
                SizeNumber = ConsoleHelper.ReadDecimal($"Número [{existing.Value!.SizeNumber}]: "),
                Active = ConsoleHelper.ReadBool("¿Activo?")
            };
            if (dto.SizeNumber == 0) dto.SizeNumber = existing.Value.SizeNumber;
            var result = await _service.UpdateAsync(dto);
            if (result.IsSuccess) ConsoleHelper.ShowSuccess("Talle actualizado.");
            else ConsoleHelper.ShowError(result.Error!);
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    public class ShoeMenu
    {
        private readonly IShoeService _shoeService;
        private readonly IBrandService _brandService;
        private readonly ISportService _sportService;
        private readonly ISizeService _sizeService;

        public ShoeMenu(IShoeService shoeService, IBrandService brandService,
            ISportService sportService, ISizeService sizeService)
        {
            _shoeService = shoeService;
            _brandService = brandService;
            _sportService = sportService;
            _sizeService = sizeService;
        }

        public async Task RunAsync()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.ShowTitle("ZAPATILLAS");
                Console.WriteLine("1 - Listar\n2 - Ver detalle\n3 - Agregar\n4 - Editar\n5 - Eliminar\n0 - Volver");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1": await ListAsync(); break;
                    case "2": await DetailAsync(); break;
                    case "3": await AddAsync(); break;
                    case "4": await EditAsync(); break;
                    case "5": await DeleteAsync(); break;
                    case "0": back = true; break;
                    default: ConsoleHelper.ShowError("Opción inválida."); break;
                }
            }
        }

        private async Task ListAsync()
        {
            var result = await _shoeService.GetAllAsync();
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            PrintShoeTable(result.Value!);
        }

        private async Task DetailAsync()
        {
            int id = ConsoleHelper.ReadInt("ID de la zapatilla: ");
            var result = await _shoeService.GetByIdAsync(id);
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            var s = result.Value!;
            Console.WriteLine($"\nID: {s.ShoeId}");
            Console.WriteLine($"Modelo: {s.Model}");
            Console.WriteLine($"Precio: ${s.Price:N2}");
            Console.WriteLine($"Marca: {s.BrandName}");
            Console.WriteLine($"Deporte: {s.SportName}");
            Console.WriteLine($"Género: {s.GenreName}");
            Console.WriteLine($"Activa: {(s.Active ? "Sí" : "No")}");
            Console.WriteLine($"Descripción: {s.Description}");
        }

        private async Task AddAsync()
        {
            ConsoleHelper.ShowTitle("NUEVA ZAPATILLA");
            await ShowBrandsAsync();
            await ShowSportsAsync();
            await ShowGenresAsync();

            var dto = new CreateShoeDto
            {
                BrandId = ConsoleHelper.ReadInt("ID Marca: "),
                SportId = ConsoleHelper.ReadInt("ID Deporte: "),
                GenreId = ConsoleHelper.ReadInt("ID Género: "),
                Model = ConsoleHelper.ReadString("Modelo: "),
                Description = ConsoleHelper.ReadString("Descripción: "),
                Price = ConsoleHelper.ReadDecimal("Precio: ")
            };
            var result = await _shoeService.AddAsync(dto);
            if (result.IsSuccess) ConsoleHelper.ShowSuccess("Zapatilla agregada.");
            else ConsoleHelper.ShowError(result.Error!);
        }

        private async Task EditAsync()
        {
            int id = ConsoleHelper.ReadInt("ID de la zapatilla a editar: ");
            var existing = await _shoeService.GetByIdAsync(id);
            if (!existing.IsSuccess) { ConsoleHelper.ShowError(existing.Error!); return; }
            var e = existing.Value!;
            await ShowBrandsAsync(); await ShowSportsAsync(); await ShowGenresAsync();
            var dto = new UpdateShoeDto
            {
                ShoeId = id,
                BrandId = ConsoleHelper.ReadInt($"ID Marca [{e.BrandId}]: "),
                SportId = ConsoleHelper.ReadInt($"ID Deporte [{e.SportId}]: "),
                GenreId = ConsoleHelper.ReadInt($"ID Género [{e.GenreId}]: "),
                Model = ConsoleHelper.ReadString($"Modelo [{e.Model}]: "),
                Description = ConsoleHelper.ReadString($"Descripción: "),
                Price = ConsoleHelper.ReadDecimal($"Precio [{e.Price}]: "),
                Active = ConsoleHelper.ReadBool("¿Activa?")
            };
            if (dto.BrandId == 0) dto.BrandId = e.BrandId;
            if (dto.SportId == 0) dto.SportId = e.SportId;
            if (dto.GenreId == 0) dto.GenreId = e.GenreId;
            if (string.IsNullOrWhiteSpace(dto.Model)) dto.Model = e.Model;
            if (string.IsNullOrWhiteSpace(dto.Description)) dto.Description = e.Description;
            if (dto.Price == 0) dto.Price = e.Price;
            var result = await _shoeService.UpdateAsync(dto);
            if (result.IsSuccess) ConsoleHelper.ShowSuccess("Zapatilla actualizada.");
            else ConsoleHelper.ShowError(result.Error!);
        }

        private async Task DeleteAsync()
        {
            int id = ConsoleHelper.ReadInt("ID de la zapatilla a eliminar: ");
            var result = await _shoeService.DeleteAsync(id);
            if (result.IsSuccess) ConsoleHelper.ShowSuccess("Zapatilla desactivada.");
            else ConsoleHelper.ShowError(result.Error!);
        }

        private static void PrintShoeTable(IEnumerable<ShoeDto> shoes)
        {
            Console.WriteLine($"\n{"ID",-5} {"Modelo",-20} {"Marca",-15} {"Deporte",-12} {"Precio",-12} {"Activa",-6}");
            Console.WriteLine(new string('-', 72));
            foreach (var s in shoes)
                Console.WriteLine($"{s.ShoeId,-5} {s.Model,-20} {s.BrandName,-15} {s.SportName,-12} ${s.Price,-11:N2} {(s.Active ? "Sí" : "No"),-6}");
        }

        private async Task ShowBrandsAsync()
        {
            var r = await _brandService.GetAllAsync();
            if (r.IsSuccess)
            {
                Console.WriteLine("\nMarcas disponibles:");
                foreach (var b in r.Value!) Console.WriteLine($"  {b.BrandId} - {b.BrandName}");
            }
        }

        private async Task ShowSportsAsync()
        {
            var r = await _sportService.GetAllAsync();
            if (r.IsSuccess)
            {
                Console.WriteLine("\nDeportes disponibles:");
                foreach (var s in r.Value!) Console.WriteLine($"  {s.SportId} - {s.SportName}");
            }
        }

        private async Task ShowGenresAsync()
        {
            // Genres are fixed in DB; show hardcoded for simplicity
            Console.WriteLine("\nGéneros: 1-Masculino  2-Femenino  3-Unisex");
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    public class ReportsMenu
    {
        private readonly IShoeService _shoeService;
        private readonly IBrandService _brandService;
        private readonly ISportService _sportService;
        private readonly ISizeService _sizeService;

        public ReportsMenu(IShoeService shoeService, IBrandService brandService,
            ISportService sportService, ISizeService sizeService)
        {
            _shoeService = shoeService;
            _brandService = brandService;
            _sportService = sportService;
            _sizeService = sizeService;
        }

        public async Task RunAsync()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.ShowTitle("REPORTES");
                Console.WriteLine("1 - Filtrar por marca");
                Console.WriteLine("2 - Filtrar por deporte");
                Console.WriteLine("3 - Filtrar por talle");
                Console.WriteLine("4 - Ordenar por modelo");
                Console.WriteLine("5 - Ordenar por precio");
                Console.WriteLine("6 - Ordenar por marca");
                Console.WriteLine("0 - Volver");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1": await FilterByBrandAsync(); break;
                    case "2": await FilterBySportAsync(); break;
                    case "3": await FilterBySizeAsync(); break;
                    case "4": await SortByModelAsync(); break;
                    case "5": await SortByPriceAsync(); break;
                    case "6": await SortByBrandAsync(); break;
                    case "0": back = true; break;
                    default: ConsoleHelper.ShowError("Opción inválida."); break;
                }
            }
        }

        private async Task FilterByBrandAsync()
        {
            var brands = await _brandService.GetAllAsync();
            if (!brands.IsSuccess) { ConsoleHelper.ShowError(brands.Error!); return; }
            Console.WriteLine("\nMarcas:");
            foreach (var b in brands.Value!) Console.WriteLine($"  {b.BrandId} - {b.BrandName}");
            int id = ConsoleHelper.ReadInt("ID de marca: ");
            var result = await _shoeService.GetByBrandAsync(id);
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            PrintShoeTable(result.Value!);
        }

        private async Task FilterBySportAsync()
        {
            var sports = await _sportService.GetAllAsync();
            if (!sports.IsSuccess) { ConsoleHelper.ShowError(sports.Error!); return; }
            Console.WriteLine("\nDeportes:");
            foreach (var s in sports.Value!) Console.WriteLine($"  {s.SportId} - {s.SportName}");
            int id = ConsoleHelper.ReadInt("ID de deporte: ");
            var result = await _shoeService.GetBySportAsync(id);
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            PrintShoeTable(result.Value!);
        }

        private async Task FilterBySizeAsync()
        {
            var sizes = await _sizeService.GetAllAsync();
            if (!sizes.IsSuccess) { ConsoleHelper.ShowError(sizes.Error!); return; }
            Console.WriteLine("\nTalles:");
            foreach (var s in sizes.Value!) Console.WriteLine($"  {s.SizeId} - {s.SizeNumber}");
            int id = ConsoleHelper.ReadInt("ID de talle: ");
            var result = await _shoeService.GetBySizeAsync(id);
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            PrintShoeTable(result.Value!);
        }

        private async Task SortByModelAsync()
        {
            var result = await _shoeService.GetOrderedByModelAsync();
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            PrintShoeTable(result.Value!);
        }

        private async Task SortByPriceAsync()
        {
            var result = await _shoeService.GetOrderedByPriceAsync();
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            PrintShoeTable(result.Value!);
        }

        private async Task SortByBrandAsync()
        {
            var result = await _shoeService.GetOrderedByBrandAsync();
            if (!result.IsSuccess) { ConsoleHelper.ShowError(result.Error!); return; }
            PrintShoeTable(result.Value!);
        }

        private static void PrintShoeTable(IEnumerable<ShoeDto> shoes)
        {
            Console.WriteLine($"\n{"ID",-5} {"Modelo",-20} {"Marca",-15} {"Deporte",-12} {"Precio",-12}");
            Console.WriteLine(new string('-', 66));
            foreach (var s in shoes)
                Console.WriteLine($"{s.ShoeId,-5} {s.Model,-20} {s.BrandName,-15} {s.SportName,-12} ${s.Price,-11:N2}");
        }
    }
}
