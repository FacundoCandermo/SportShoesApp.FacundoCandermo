using FluentValidation;
using SportShoesApp.DTOs;

namespace SportShoesApp.Validators
{
    public class CreateBrandValidator : AbstractValidator<CreateBrandDto>
    {
        public CreateBrandValidator()
        {
            RuleFor(x => x.BrandName)
                .NotEmpty().WithMessage("El nombre de la marca es obligatorio.")
                .MaximumLength(50).WithMessage("El nombre no puede superar los 50 caracteres.");
        }
    }

    public class UpdateBrandValidator : AbstractValidator<UpdateBrandDto>
    {
        public UpdateBrandValidator()
        {
            RuleFor(x => x.BrandId).GreaterThan(0).WithMessage("Id inválido.");
            RuleFor(x => x.BrandName)
                .NotEmpty().WithMessage("El nombre de la marca es obligatorio.")
                .MaximumLength(50);
        }
    }

    public class CreateSportValidator : AbstractValidator<CreateSportDto>
    {
        public CreateSportValidator()
        {
            RuleFor(x => x.SportName)
                .NotEmpty().WithMessage("El nombre del deporte es obligatorio.")
                .MaximumLength(20);
        }
    }

    public class UpdateSportValidator : AbstractValidator<UpdateSportDto>
    {
        public UpdateSportValidator()
        {
            RuleFor(x => x.SportId).GreaterThan(0).WithMessage("Id inválido.");
            RuleFor(x => x.SportName)
                .NotEmpty().WithMessage("El nombre del deporte es obligatorio.")
                .MaximumLength(20);
        }
    }

    public class UpdateSizeValidator : AbstractValidator<UpdateSizeDto>
    {
        public UpdateSizeValidator()
        {
            RuleFor(x => x.SizeId).GreaterThan(0).WithMessage("Id inválido.");
            RuleFor(x => x.SizeNumber)
                .GreaterThan(0).WithMessage("El talle debe ser mayor a 0.");
        }
    }

    public class CreateShoeValidator : AbstractValidator<CreateShoeDto>
    {
        public CreateShoeValidator()
        {
            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("El modelo es obligatorio.")
                .MaximumLength(150);
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("El precio debe ser mayor a 0.");
            RuleFor(x => x.BrandId)
                .GreaterThan(0).WithMessage("La marca es obligatoria.");
            RuleFor(x => x.SportId)
                .GreaterThan(0).WithMessage("El deporte es obligatorio.");
            RuleFor(x => x.GenreId)
                .GreaterThan(0).WithMessage("El género es obligatorio.");
        }
    }

    public class UpdateShoeValidator : AbstractValidator<UpdateShoeDto>
    {
        public UpdateShoeValidator()
        {
            RuleFor(x => x.ShoeId).GreaterThan(0).WithMessage("Id inválido.");
            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("El modelo es obligatorio.")
                .MaximumLength(150);
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("El precio debe ser mayor a 0.");
            RuleFor(x => x.BrandId).GreaterThan(0).WithMessage("La marca es obligatoria.");
            RuleFor(x => x.SportId).GreaterThan(0).WithMessage("El deporte es obligatorio.");
            RuleFor(x => x.GenreId).GreaterThan(0).WithMessage("El género es obligatorio.");
        }
    }
}
