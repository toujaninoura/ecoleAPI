namespace EcoleAPI.Application.DTOs;

public record ProfesseurDto(
    int Id,
    string Nom,
    string Prenom,
    string Email,
    string Specialite,
    DateTime DateEmbauche,
    bool IsActive
);

public record CreateProfesseurRequest(
    string Nom,
    string Prenom,
    string Email,
    string Specialite,
    DateTime DateEmbauche
);

public record UpdateProfesseurRequest(
    string Nom,
    string Prenom,
    string Email,
    string Specialite,
    DateTime DateEmbauche,
    bool IsActive
);
