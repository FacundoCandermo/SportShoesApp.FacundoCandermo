using SportShoesApp.Repositories.Interfaces;

namespace SportShoesApp.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBrandRepository Brands { get; }
        ISportRepository Sports { get; }
        ISizeRepository Sizes { get; }
        IShoeRepository Shoes { get; }
        Task<int> SaveChangesAsync();
    }
}
