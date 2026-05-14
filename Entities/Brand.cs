namespace SportShoesApp.Entities
{
    public class Brand
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool Active { get; set; } = true;

        public ICollection<Shoe> Shoes { get; set; } = new List<Shoe>();
    }
}
