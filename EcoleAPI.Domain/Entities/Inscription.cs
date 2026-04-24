namespace EcoleAPI.Domain.Entities;

public class Inscription
{
    public int Id { get; set; }
    public int EtudiantId { get; set; }
    public int CoursId { get; set; }
    public DateTime DateInscription { get; set; }

    public Etudiant Etudiant { get; set; } = null!;
    public Cours Cours { get; set; } = null!;
}
