using EcoleAPI.Application.DTOs;
using FluentValidation;

namespace EcoleAPI.Application.Validators;

public class CreateCoursValidator : AbstractValidator<CreateCoursRequest>
{
    public CreateCoursValidator()
    {
        RuleFor(x => x.Titre)
            .NotEmpty().WithMessage("Le titre est obligatoire.")
            .MaximumLength(200).WithMessage("Le titre ne doit pas depasser 200 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("La description ne doit pas depasser 1000 caracteres.");

        RuleFor(x => x.Credits)
            .InclusiveBetween(1, 10).WithMessage("Les credits doivent etre entre 1 et 10.");

        RuleFor(x => x.MaxEtudiants)
            .InclusiveBetween(1, 200).WithMessage("Le nombre max d'etudiants doit etre entre 1 et 200.");
    }
}
