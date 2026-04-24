namespace EcoleAPI.Application.DTOs;

public record CoursDto(
    int Id,
    string Titre,
    string Description,
    int Credits,
    int MaxEtudiants,
    int? ProfesseurId,
    string? ProfesseurNomComplet
);

public record CreateCoursRequest(
    string Titre,
    string Description,
    int Credits,
    int MaxEtudiants,
    int? ProfesseurId
);

public record UpdateCoursRequest(
    string Titre,
    string Description,
    int Credits,
    int MaxEtudiants,
    int? ProfesseurId
);
