namespace SportShoesApp.Entities
{
    public class ShoeSize
    {
        public int ShoeId { get; set; }
        public int SizeId { get; set; }
        public int ColorId { get; set; }
        public int ShoeSizeId { get; set; }
        public int QuantityInStock { get; set; }

        public Shoe Shoe { get; set; } = null!;
        public Size Size { get; set; } = null!;
    }
}
