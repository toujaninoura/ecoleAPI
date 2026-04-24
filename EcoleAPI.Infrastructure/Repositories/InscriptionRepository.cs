using EcoleAPI.Application.Interfaces;
using EcoleAPI.Domain.Entities;
using EcoleAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EcoleAPI.Infrastructure.Repositories;

public class InscriptionRepository : Repository<Inscription>, IInscriptionRepository
{
    public InscriptionRepository(EcoleDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsAsync(int etudiantId, int coursId)
    {
        return await _dbSet.AsNoTracking()
            .AnyAsync(i => i.EtudiantId == etudiantId && i.CoursId == coursId);
    }

    public async Task<IEnumerable<Inscription>> GetByEtudiantAsync(int etudiantId)
    {
        return await _dbSet.AsNoTracking()
            .Include(i => i.Cours)
            .Where(i => i.EtudiantId == etudiantId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Inscription>> GetByCoursAsync(int coursId)
    {
        return await _dbSet.AsNoTracking()
            .Include(i => i.Etudiant)
            .Where(i => i.CoursId == coursId)
            .ToListAsync();
    }
}
