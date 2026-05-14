using SportShoesApp.Entities;

namespace SportShoesApp.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }

    public interface IBrandRepository : IGenericRepository<Brand>
    {
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    }

    public interface ISportRepository : IGenericRepository<Sport>
    {
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    }

    public interface ISizeRepository : IGenericRepository<Size>
    {
        Task<bool> ExistsByNumberAsync(decimal number, int? excludeId = null);
    }

    public interface IShoeRepository : IGenericRepository<Shoe>
    {
        Task<IEnumerable<Shoe>> GetAllWithDetailsAsync();
        Task<Shoe?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Shoe>> GetByBrandAsync(int brandId);
        Task<IEnumerable<Shoe>> GetBySportAsync(int sportId);
        Task<IEnumerable<Shoe>> GetBySizeAsync(int sizeId);
        Task<bool> ExistsDuplicateAsync(int brandId, string model, int? excludeId = null);
    }
}
