namespace EcoleAPI.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IEtudiantRepository Etudiants { get; }
    IProfesseurRepository Professeurs { get; }
    ICoursRepository Cours { get; }
    IInscriptionRepository Inscriptions { get; }
    INoteRepository Notes { get; }

    Task<int> SaveChangesAsync();
}
