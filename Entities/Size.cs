namespace SportShoesApp.Entities
{
    public class Size
    {
        public int SizeId { get; set; }
        public decimal SizeNumber { get; set; }
        public bool Active { get; set; } = true;

        public ICollection<ShoeSize> ShoeSizes { get; set; } = new List<ShoeSize>();
    }
}
