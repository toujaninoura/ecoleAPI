namespace EcoleAPI.Application.DTOs;

public record InscriptionDto(
    int Id,
    int EtudiantId,
    string EtudiantNomComplet,
    int CoursId,
    string CoursTitre,
    DateTime DateInscription
);

public record CreateInscriptionRequest(
    int EtudiantId,
    int CoursId
);
