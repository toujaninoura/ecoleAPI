namespace EcoleAPI.Domain.Entities;

public class Note
{
    public int Id { get; set; }
    public int EtudiantId { get; set; }
    public int CoursId { get; set; }
    public decimal Valeur { get; set; }
    public DateTime DateAttribution { get; set; }

    public Etudiant Etudiant { get; set; } = null!;
    public Cours Cours { get; set; } = null!;
}
