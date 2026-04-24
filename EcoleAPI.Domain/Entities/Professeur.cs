namespace EcoleAPI.Domain.Entities;

public class Professeur
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Specialite { get; set; } = string.Empty;
    public DateTime DateEmbauche { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Cours> Cours { get; set; } = new List<Cours>();
}
