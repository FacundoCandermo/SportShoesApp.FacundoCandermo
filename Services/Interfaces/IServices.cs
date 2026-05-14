using SportShoesApp.Common;
using SportShoesApp.DTOs;

namespace SportShoesApp.Services.Interfaces
{
    public interface IBrandService
    {
        Task<Result<IEnumerable<BrandDto>>> GetAllAsync();
        Task<Result<BrandDto>> GetByIdAsync(int id);
        Task<Result> AddAsync(CreateBrandDto dto);
        Task<Result> UpdateAsync(UpdateBrandDto dto);
        Task<Result> DeleteAsync(int id);
    }

    public interface ISportService
    {
        Task<Result<IEnumerable<SportDto>>> GetAllAsync();
        Task<Result<SportDto>> GetByIdAsync(int id);
        Task<Result> AddAsync(CreateSportDto dto);
        Task<Result> UpdateAsync(UpdateSportDto dto);
        Task<Result> DeleteAsync(int id);
    }

    public interface ISizeService
    {
        Task<Result<IEnumerable<SizeDto>>> GetAllAsync();
        Task<Result<SizeDto>> GetByIdAsync(int id);
        Task<Result> UpdateAsync(UpdateSizeDto dto);
    }

    public interface IShoeService
    {
        Task<Result<IEnumerable<ShoeDto>>> GetAllAsync();
        Task<Result<ShoeDetailDto>> GetByIdAsync(int id);
        Task<Result> AddAsync(CreateShoeDto dto);
        Task<Result> UpdateAsync(UpdateShoeDto dto);
        Task<Result> DeleteAsync(int id);
        Task<Result<IEnumerable<ShoeDto>>> GetByBrandAsync(int brandId);
        Task<Result<IEnumerable<ShoeDto>>> GetBySportAsync(int sportId);
        Task<Result<IEnumerable<ShoeDto>>> GetBySizeAsync(int sizeId);
        Task<Result<IEnumerable<ShoeDto>>> GetOrderedByModelAsync();
        Task<Result<IEnumerable<ShoeDto>>> GetOrderedByPriceAsync();
        Task<Result<IEnumerable<ShoeDto>>> GetOrderedByBrandAsync();
    }
}
