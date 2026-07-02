using FluentValidation;
using PantryAssistant.API.DTOs.Pantry;

namespace PantryAssistant.API.Validators
{
    public class CreatePantryItemValidator : AbstractValidator<CreatePantryItemRequest>
    {
        public CreatePantryItemValidator()
        {
            RuleFor(x => x.IngredientId)
                .GreaterThan(0).WithMessage("Sastojak je obavezan.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Količina mora biti veća od 0.");

            RuleFor(x => x.ExpirationDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("Datum isteka mora biti u budućnosti.");
        }
    }
}