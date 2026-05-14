namespace SportShoesApp.DTOs
{
    // ── Brand ──────────────────────────────────────────────────────────────
    public class BrandDto
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool Active { get; set; }
    }

    public class CreateBrandDto
    {
        public string BrandName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }

    public class UpdateBrandDto
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool Active { get; set; }
    }

    // ── Sport ──────────────────────────────────────────────────────────────
    public class SportDto
    {
        public int SportId { get; set; }
        public string SportName { get; set; } = string.Empty;
        public bool Active { get; set; }
    }

    public class CreateSportDto
    {
        public string SportName { get; set; } = string.Empty;
    }

    public class UpdateSportDto
    {
        public int SportId { get; set; }
        public string SportName { get; set; } = string.Empty;
        public bool Active { get; set; }
    }

    // ── Size ───────────────────────────────────────────────────────────────
    public class SizeDto
    {
        public int SizeId { get; set; }
        public decimal SizeNumber { get; set; }
        public bool Active { get; set; }
    }

    public class UpdateSizeDto
    {
        public int SizeId { get; set; }
        public decimal SizeNumber { get; set; }
        public bool Active { get; set; }
    }

    // ── Genre ──────────────────────────────────────────────────────────────
    public class GenreDto
    {
        public int GenreId { get; set; }
        public string GenreName { get; set; } = string.Empty;
        public bool Active { get; set; }
    }

    // ── Shoe ───────────────────────────────────────────────────────────────
    public class ShoeDto
    {
        public int ShoeId { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool Active { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string SportName { get; set; } = string.Empty;
        public string GenreName { get; set; } = string.Empty;
    }

    public class ShoeDetailDto : ShoeDto
    {
        public int BrandId { get; set; }
        public int SportId { get; set; }
        public int GenreId { get; set; }
    }

    public class CreateShoeDto
    {
        public int BrandId { get; set; }
        public int SportId { get; set; }
        public int GenreId { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class UpdateShoeDto
    {
        public int ShoeId { get; set; }
        public int BrandId { get; set; }
        public int SportId { get; set; }
        public int GenreId { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool Active { get; set; }
    }
}
