using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SportShoesApp.Common;
using SportShoesApp.DTOs;
using SportShoesApp.Entities;
using SportShoesApp.Repositories.Interfaces;
using SportShoesApp.Services.Interfaces;

namespace SportShoesApp.Services
{
    public class SizeService : ISizeService
    {
        private readonly IUnitOfWork _uow;
        private readonly IValidator<UpdateSizeDto> _updateValidator;

        public SizeService(IUnitOfWork uow, IValidator<UpdateSizeDto> updateValidator)
        {
            _uow = uow;
            _updateValidator = updateValidator;
        }

        public async Task<Result<IEnumerable<SizeDto>>> GetAllAsync()
        {
            var sizes = await _uow.Sizes.GetAllAsync();
            var dtos = sizes.Select(s => new SizeDto
            {
                SizeId = s.SizeId,
                SizeNumber = s.SizeNumber,
                Active = s.Active
            });
            return Result<IEnumerable<SizeDto>>.Success(dtos);
        }

        public async Task<Result<SizeDto>> GetByIdAsync(int id)
        {
            var size = await _uow.Sizes.GetByIdAsync(id);
            if (size == null)
                return Result<SizeDto>.Failure("Talle no encontrado.");

            return Result<SizeDto>.Success(new SizeDto
            {
                SizeId = size.SizeId,
                SizeNumber = size.SizeNumber,
                Active = size.Active
            });
        }

        public async Task<Result> UpdateAsync(UpdateSizeDto dto)
        {
            var validation = await _updateValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return Result.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

            var size = await _uow.Sizes.GetByIdAsync(dto.SizeId);
            if (size == null)
                return Result.Failure("Talle no encontrado.");

            if (await _uow.Sizes.ExistsByNumberAsync(dto.SizeNumber, dto.SizeId))
                return Result.Failure($"Ya existe un talle con el número {dto.SizeNumber}.");

            size.SizeNumber = dto.SizeNumber;
            size.Active = dto.Active;
            _uow.Sizes.Update(size);
            await _uow.SaveChangesAsync();
            return Result.Success();
        }
    }

    public class ShoeService : IShoeService
    {
        private readonly IUnitOfWork _uow;
        private readonly IValidator<CreateShoeDto> _createValidator;
        private readonly IValidator<UpdateShoeDto> _updateValidator;

        public ShoeService(IUnitOfWork uow,
            IValidator<CreateShoeDto> createValidator,
            IValidator<UpdateShoeDto> updateValidator)
        {
            _uow = uow;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        private static ShoeDto MapToDto(Shoe s) => new ShoeDto
        {
            ShoeId = s.ShoeId,
            Model = s.Model,
            Description = s.Description,
            Price = s.Price,
            Active = s.Active,
            BrandName = s.Brand?.BrandName ?? "",
            SportName = s.Sport?.SportName ?? "",
            GenreName = s.Genre?.GenreName ?? ""
        };

        public async Task<Result<IEnumerable<ShoeDto>>> GetAllAsync()
        {
            var shoes = await _uow.Shoes.GetAllWithDetailsAsync();
            return Result<IEnumerable<ShoeDto>>.Success(shoes.Select(MapToDto));
        }

        public async Task<Result<ShoeDetailDto>> GetByIdAsync(int id)
        {
            var shoe = await _uow.Shoes.GetByIdWithDetailsAsync(id);
            if (shoe == null)
                return Result<ShoeDetailDto>.Failure("Zapatilla no encontrada.");

            return Result<ShoeDetailDto>.Success(new ShoeDetailDto
            {
                ShoeId = shoe.ShoeId,
                Model = shoe.Model,
                Description = shoe.Description,
                Price = shoe.Price,
                Active = shoe.Active,
                BrandId = shoe.BrandId,
                SportId = shoe.SportId,
                GenreId = shoe.GenreId,
                BrandName = shoe.Brand?.BrandName ?? "",
                SportName = shoe.Sport?.SportName ?? "",
                GenreName = shoe.Genre?.GenreName ?? ""
            });
        }

        public async Task<Result> AddAsync(CreateShoeDto dto)
        {
            var validation = await _createValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return Result.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

            if (await _uow.Shoes.ExistsDuplicateAsync(dto.BrandId, dto.Model))
                return Result.Failure("Ya existe una zapatilla con ese modelo y marca.");

            await _uow.Shoes.AddAsync(new Shoe
            {
                BrandId = dto.BrandId,
                SportId = dto.SportId,
                GenreId = dto.GenreId,
                Model = dto.Model,
                Description = dto.Description,
                Price = dto.Price,
                Active = true
            });
            await _uow.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> UpdateAsync(UpdateShoeDto dto)
        {
            var validation = await _updateValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return Result.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

            var shoe = await _uow.Shoes.GetByIdAsync(dto.ShoeId);
            if (shoe == null)
                return Result.Failure("Zapatilla no encontrada.");

            if (await _uow.Shoes.ExistsDuplicateAsync(dto.BrandId, dto.Model, dto.ShoeId))
                return Result.Failure("Ya existe otra zapatilla con ese modelo y marca.");

            shoe.BrandId = dto.BrandId;
            shoe.SportId = dto.SportId;
            shoe.GenreId = dto.GenreId;
            shoe.Model = dto.Model;
            shoe.Description = dto.Description;
            shoe.Price = dto.Price;
            shoe.Active = dto.Active;
            _uow.Shoes.Update(shoe);
            await _uow.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var shoe = await _uow.Shoes.GetByIdAsync(id);
            if (shoe == null)
                return Result.Failure("Zapatilla no encontrada.");

            shoe.Active = false;
            _uow.Shoes.Update(shoe);
            await _uow.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result<IEnumerable<ShoeDto>>> GetByBrandAsync(int brandId)
        {
            var shoes = await _uow.Shoes.GetByBrandAsync(brandId);
            return Result<IEnumerable<ShoeDto>>.Success(shoes.Select(MapToDto));
        }

        public async Task<Result<IEnumerable<ShoeDto>>> GetBySportAsync(int sportId)
        {
            var shoes = await _uow.Shoes.GetBySportAsync(sportId);
            return Result<IEnumerable<ShoeDto>>.Success(shoes.Select(MapToDto));
        }

        public async Task<Result<IEnumerable<ShoeDto>>> GetBySizeAsync(int sizeId)
        {
            var shoes = await _uow.Shoes.GetBySizeAsync(sizeId);
            return Result<IEnumerable<ShoeDto>>.Success(shoes.Select(MapToDto));
        }

        public async Task<Result<IEnumerable<ShoeDto>>> GetOrderedByModelAsync()
        {
            var shoes = await _uow.Shoes.GetAllWithDetailsAsync();
            return Result<IEnumerable<ShoeDto>>.Success(shoes.OrderBy(s => s.Model).Select(MapToDto));
        }

        public async Task<Result<IEnumerable<ShoeDto>>> GetOrderedByPriceAsync()
        {
            var shoes = await _uow.Shoes.GetAllWithDetailsAsync();
            return Result<IEnumerable<ShoeDto>>.Success(shoes.OrderBy(s => s.Price).Select(MapToDto));
        }

        public async Task<Result<IEnumerable<ShoeDto>>> GetOrderedByBrandAsync()
        {
            var shoes = await _uow.Shoes.GetAllWithDetailsAsync();
            return Result<IEnumerable<ShoeDto>>.Success(shoes.OrderBy(s => s.Brand?.BrandName).Select(MapToDto));
        }
    }
}
