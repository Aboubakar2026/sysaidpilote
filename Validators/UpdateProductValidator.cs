using FluentValidation;
using ApiProject.DTOs;

namespace ApiProject.Validators
{
    /// <summary>
    /// Valide les données du DTO de mise à jour de produit.
    /// </summary>
    public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Le nom du produit est requis.")
                .MaximumLength(100).WithMessage("Le nom du produit ne peut pas dépasser 100 caractères.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Le prix doit être supérieur à 0.");
        }
    }
}