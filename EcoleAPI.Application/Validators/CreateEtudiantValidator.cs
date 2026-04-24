using EcoleAPI.Application.DTOs;
using FluentValidation;

namespace EcoleAPI.Application.Validators;

public class CreateEtudiantValidator : AbstractValidator<CreateEtudiantRequest>
{
    public CreateEtudiantValidator()
    {
        RuleFor(x => x.Nom)
            .NotEmpty().WithMessage("Le nom est obligatoire.")
            .MaximumLength(100).WithMessage("Le nom ne doit pas depasser 100 caracteres.");

        RuleFor(x => x.Prenom)
            .NotEmpty().WithMessage("Le prenom est obligatoire.")
            .MaximumLength(100).WithMessage("Le prenom ne doit pas depasser 100 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("L'email est obligatoire.")
            .EmailAddress().WithMessage("L'email n'est pas valide.")
            .MaximumLength(200).WithMessage("L'email ne doit pas depasser 200 caracteres.");

        RuleFor(x => x.DateNaissance)
            .NotEmpty().WithMessage("La date de naissance est obligatoire.")
            .LessThan(DateTime.Today.AddYears(-16)).WithMessage("L'etudiant doit avoir au moins 16 ans.");
    }
}
