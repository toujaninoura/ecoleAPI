using EcoleAPI.Application.Interfaces;
using EcoleAPI.Infrastructure.Data;

namespace EcoleAPI.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly EcoleDbContext _context;
    private bool _disposed;

    public IEtudiantRepository Etudiants { get; }
    public IProfesseurRepository Professeurs { get; }
    public ICoursRepository Cours { get; }
    public IInscriptionRepository Inscriptions { get; }
    public INoteRepository Notes { get; }

    public UnitOfWork(EcoleDbContext context)
    {
        _context = context;
        Etudiants = new EtudiantRepository(context);
        Professeurs = new ProfesseurRepository(context);
        Cours = new CoursRepository(context);
        Inscriptions = new InscriptionRepository(context);
        Notes = new NoteRepository(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();
        }
        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
