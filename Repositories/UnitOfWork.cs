using SportShoesApp.Data;
using SportShoesApp.Repositories.Interfaces;

namespace SportShoesApp.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IBrandRepository Brands { get; }
        public ISportRepository Sports { get; }
        public ISizeRepository Sizes { get; }
        public IShoeRepository Shoes { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Brands = new BrandRepository(context);
            Sports = new SportRepository(context);
            Sizes = new SizeRepository(context);
            Shoes = new ShoeRepository(context);
        }

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();

        public void Dispose()
            => _context.Dispose();
    }
}
