namespace EcoleAPI.Domain.Entities;

public class Cours
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Credits { get; set; }
    public int MaxEtudiants { get; set; } = 30;
    public int? ProfesseurId { get; set; }

    public Professeur? Professeur { get; set; }
    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}
