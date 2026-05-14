using FluentValidation;
using SportShoesApp.Common;
using SportShoesApp.DTOs;
using SportShoesApp.Entities;
using SportShoesApp.Repositories.Interfaces;
using SportShoesApp.Services.Interfaces;

namespace SportShoesApp.Services
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _uow;
        private readonly IValidator<CreateBrandDto> _createValidator;
        private readonly IValidator<UpdateBrandDto> _updateValidator;

        public BrandService(IUnitOfWork uow,
            IValidator<CreateBrandDto> createValidator,
            IValidator<UpdateBrandDto> updateValidator)
        {
            _uow = uow;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<Result<IEnumerable<BrandDto>>> GetAllAsync()
        {
            var brands = await _uow.Brands.GetAllAsync();
            var dtos = brands.Select(b => new BrandDto
            {
                BrandId = b.BrandId,
                BrandName = b.BrandName,
                ImageUrl = b.ImageUrl,
                Active = b.Active
            });
            return Result<IEnumerable<BrandDto>>.Success(dtos);
        }

        public async Task<Result<BrandDto>> GetByIdAsync(int id)
        {
            var brand = await _uow.Brands.GetByIdAsync(id);
            if (brand == null)
                return Result<BrandDto>.Failure("Marca no encontrada.");

            return Result<BrandDto>.Success(new BrandDto
            {
                BrandId = brand.BrandId,
                BrandName = brand.BrandName,
                ImageUrl = brand.ImageUrl,
                Active = brand.Active
            });
        }

        public async Task<Result> AddAsync(CreateBrandDto dto)
        {
            var validation = await _createValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return Result.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

            if (await _uow.Brands.ExistsByNameAsync(dto.BrandName))
                return Result.Failure($"Ya existe una marca con el nombre '{dto.BrandName}'.");

            await _uow.Brands.AddAsync(new Brand
            {
                BrandName = dto.BrandName,
                ImageUrl = dto.ImageUrl,
                Active = true
            });
            await _uow.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> UpdateAsync(UpdateBrandDto dto)
        {
            var validation = await _updateValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return Result.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

            var brand = await _uow.Brands.GetByIdAsync(dto.BrandId);
            if (brand == null)
                return Result.Failure("Marca no encontrada.");

            if (await _uow.Brands.ExistsByNameAsync(dto.BrandName, dto.BrandId))
                return Result.Failure($"Ya existe otra marca con el nombre '{dto.BrandName}'.");

            brand.BrandName = dto.BrandName;
            brand.ImageUrl = dto.ImageUrl;
            brand.Active = dto.Active;
            _uow.Brands.Update(brand);
            await _uow.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var brand = await _uow.Brands.GetByIdAsync(id);
            if (brand == null)
                return Result.Failure("Marca no encontrada.");

            // Soft delete
            brand.Active = false;
            _uow.Brands.Update(brand);
            await _uow.SaveChangesAsync();
            return Result.Success();
        }
    }

    public class SportService : ISportService
    {
        private readonly IUnitOfWork _uow;
        private readonly IValidator<CreateSportDto> _createValidator;
        private readonly IValidator<UpdateSportDto> _updateValidator;

        public SportService(IUnitOfWork uow,
            IValidator<CreateSportDto> createValidator,
            IValidator<UpdateSportDto> updateValidator)
        {
            _uow = uow;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<Result<IEnumerable<SportDto>>> GetAllAsync()
        {
            var sports = await _uow.Sports.GetAllAsync();
            var dtos = sports.Select(s => new SportDto
            {
                SportId = s.SportId,
                SportName = s.SportName,
                Active = s.Active
            });
            return Result<IEnumerable<SportDto>>.Success(dtos);
        }

        public async Task<Result<SportDto>> GetByIdAsync(int id)
        {
            var sport = await _uow.Sports.GetByIdAsync(id);
            if (sport == null)
                return Result<SportDto>.Failure("Deporte no encontrado.");

            return Result<SportDto>.Success(new SportDto
            {
                SportId = sport.SportId,
                SportName = sport.SportName,
                Active = sport.Active
            });
        }

        public async Task<Result> AddAsync(CreateSportDto dto)
        {
            var validation = await _createValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return Result.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

            if (await _uow.Sports.ExistsByNameAsync(dto.SportName))
                return Result.Failure($"Ya existe un deporte con el nombre '{dto.SportName}'.");

            await _uow.Sports.AddAsync(new Sport { SportName = dto.SportName, Active = true });
            await _uow.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> UpdateAsync(UpdateSportDto dto)
        {
            var validation = await _updateValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return Result.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

            var sport = await _uow.Sports.GetByIdAsync(dto.SportId);
            if (sport == null)
                return Result.Failure("Deporte no encontrado.");

            if (await _uow.Sports.ExistsByNameAsync(dto.SportName, dto.SportId))
                return Result.Failure($"Ya existe otro deporte con el nombre '{dto.SportName}'.");

            sport.SportName = dto.SportName;
            sport.Active = dto.Active;
            _uow.Sports.Update(sport);
            await _uow.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var sport = await _uow.Sports.GetByIdAsync(id);
            if (sport == null)
                return Result.Failure("Deporte no encontrado.");

            sport.Active = false;
            _uow.Sports.Update(sport);
            await _uow.SaveChangesAsync();
            return Result.Success();
        }
    }
}
