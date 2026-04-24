namespace EcoleAPI.Domain.Entities;

public class Etudiant
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateNaissance { get; set; }
    public DateTime DateInscription { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}
