namespace SportShoesApp.Entities
{
    public class Genre
    {
        public int GenreId { get; set; }
        public string GenreName { get; set; } = string.Empty;
        public bool Active { get; set; } = true;

        public ICollection<Shoe> Shoes { get; set; } = new List<Shoe>();
    }
}
