using Microsoft.EntityFrameworkCore;
using SportShoesApp.Data;
using SportShoesApp.Entities;
using SportShoesApp.Repositories.Interfaces;

namespace SportShoesApp.Repositories
{
    public class BrandRepository : GenericRepository<Brand>, IBrandRepository
    {
        public BrandRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            var query = _dbSet.AsNoTracking().Where(b => b.BrandName.ToLower() == name.ToLower());
            if (excludeId.HasValue)
                query = query.Where(b => b.BrandId != excludeId.Value);
            return await query.AnyAsync();
        }
    }

    public class SportRepository : GenericRepository<Sport>, ISportRepository
    {
        public SportRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            var query = _dbSet.AsNoTracking().Where(s => s.SportName.ToLower() == name.ToLower());
            if (excludeId.HasValue)
                query = query.Where(s => s.SportId != excludeId.Value);
            return await query.AnyAsync();
        }
    }

    public class SizeRepository : GenericRepository<Size>, ISizeRepository
    {
        public SizeRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExistsByNumberAsync(decimal number, int? excludeId = null)
        {
            var query = _dbSet.AsNoTracking().Where(s => s.SizeNumber == number);
            if (excludeId.HasValue)
                query = query.Where(s => s.SizeId != excludeId.Value);
            return await query.AnyAsync();
        }
    }

    public class ShoeRepository : GenericRepository<Shoe>, IShoeRepository
    {
        public ShoeRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Shoe>> GetAllWithDetailsAsync()
            => await _dbSet
                .AsNoTracking()
                .Include(s => s.Brand)
                .Include(s => s.Sport)
                .Include(s => s.Genre)
                .ToListAsync();

        public async Task<Shoe?> GetByIdWithDetailsAsync(int id)
            => await _dbSet
                .AsNoTracking()
                .Include(s => s.Brand)
                .Include(s => s.Sport)
                .Include(s => s.Genre)
                .Include(s => s.ShoeSizes)
                    .ThenInclude(ss => ss.Size)
                .FirstOrDefaultAsync(s => s.ShoeId == id);

        public async Task<IEnumerable<Shoe>> GetByBrandAsync(int brandId)
            => await _dbSet
                .AsNoTracking()
                .Include(s => s.Brand)
                .Include(s => s.Sport)
                .Include(s => s.Genre)
                .Where(s => s.BrandId == brandId && s.Active)
                .ToListAsync();

        public async Task<IEnumerable<Shoe>> GetBySportAsync(int sportId)
            => await _dbSet
                .AsNoTracking()
                .Include(s => s.Brand)
                .Include(s => s.Sport)
                .Include(s => s.Genre)
                .Where(s => s.SportId == sportId && s.Active)
                .ToListAsync();

        public async Task<IEnumerable<Shoe>> GetBySizeAsync(int sizeId)
            => await _dbSet
                .AsNoTracking()
                .Include(s => s.Brand)
                .Include(s => s.Sport)
                .Include(s => s.Genre)
                .Include(s => s.ShoeSizes)
                .Where(s => s.ShoeSizes.Any(ss => ss.SizeId == sizeId) && s.Active)
                .ToListAsync();

        public async Task<bool> ExistsDuplicateAsync(int brandId, string model, int? excludeId = null)
        {
            var query = _dbSet.AsNoTracking()
                .Where(s => s.BrandId == brandId && s.Model.ToLower() == model.ToLower());
            if (excludeId.HasValue)
                query = query.Where(s => s.ShoeId != excludeId.Value);
            return await query.AnyAsync();
        }
    }
}
