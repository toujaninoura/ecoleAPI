namespace EcoleAPI.Application.DTOs;

public record EtudiantDto(
    int Id,
    string Nom,
    string Prenom,
    string Email,
    DateTime DateNaissance,
    DateTime DateInscription,
    bool IsActive
);

public record CreateEtudiantRequest(
    string Nom,
    string Prenom,
    string Email,
    DateTime DateNaissance
);

public record UpdateEtudiantRequest(
    string Nom,
    string Prenom,
    string Email,
    DateTime DateNaissance,
    bool IsActive
);
