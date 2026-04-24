using EcoleAPI.Application.DTOs.Auth;
using FluentValidation;

namespace EcoleAPI.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    private static readonly string[] ValidRoles = { "Admin", "Professeur", "Etudiant" };

    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("L'email est obligatoire.")
            .EmailAddress().WithMessage("L'email n'est pas valide.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Le mot de passe est obligatoire.")
            .MinimumLength(8).WithMessage("Le mot de passe doit contenir au moins 8 caracteres.");

        RuleFor(x => x.Nom)
            .NotEmpty().WithMessage("Le nom est obligatoire.");

        RuleFor(x => x.Prenom)
            .NotEmpty().WithMessage("Le prenom est obligatoire.");

        RuleFor(x => x.Role)
            .Must(r => ValidRoles.Contains(r))
            .WithMessage("Le role doit etre Admin, Professeur ou Etudiant.");
    }
}
