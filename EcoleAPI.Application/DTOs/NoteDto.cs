namespace EcoleAPI.Application.DTOs;

public record NoteDto(
    int Id,
    int EtudiantId,
    string EtudiantNomComplet,
    int CoursId,
    string CoursTitre,
    decimal Valeur,
    DateTime DateAttribution
);

public record CreateNoteRequest(
    int EtudiantId,
    int CoursId,
    decimal Valeur
);
