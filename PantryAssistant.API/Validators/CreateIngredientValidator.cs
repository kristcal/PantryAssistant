using FluentValidation;
using PantryAssistant.API.DTOs.Ingredient;

namespace PantryAssistant.API.Validators
{
    public class CreateIngredientValidator : AbstractValidator<CreateIngredientRequest>
    {
        public CreateIngredientValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Naziv sastojka je obavezan.")
                .MinimumLength(2).WithMessage("Naziv mora imati najmanje 2 karaktera.");

            RuleFor(x => x.Unit)
                .NotEmpty().WithMessage("Jedinica mere je obavezna.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Kategorija je obavezna.");
        }
    }
}