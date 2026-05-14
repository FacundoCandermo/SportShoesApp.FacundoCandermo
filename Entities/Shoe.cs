namespace SportShoesApp.Entities
{
    public class Shoe
    {
        public int ShoeId { get; set; }
        public int BrandId { get; set; }
        public int SportId { get; set; }
        public int GenreId { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool Active { get; set; } = true;

        public Brand Brand { get; set; } = null!;
        public Sport Sport { get; set; } = null!;
        public Genre Genre { get; set; } = null!;
        public ICollection<ShoeSize> ShoeSizes { get; set; } = new List<ShoeSize>();
    }
}
