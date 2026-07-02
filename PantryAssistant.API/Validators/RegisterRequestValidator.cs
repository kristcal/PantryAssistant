using FluentValidation;
using PantryAssistant.API.DTOs.Auth;

namespace PantryAssistant.API.Validators
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MinimumLength(2).WithMessage("Ime mora imati najmanje 2 karaktera.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email je obavezan.")
                .EmailAddress().WithMessage("Email nije u ispravnom formatu.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Lozinka je obavezna.")
                .MinimumLength(6).WithMessage("Lozinka mora imati najmanje 6 karaktera.")
                .Matches("[A-Z]").WithMessage("Lozinka mora sadržati veliko slovo.")
                .Matches("[0-9]").WithMessage("Lozinka mora sadržati broj.");
        }
    }
}