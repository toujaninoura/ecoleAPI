using EcoleAPI.Application.Interfaces;
using EcoleAPI.Domain.Entities;
using EcoleAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EcoleAPI.Infrastructure.Repositories;

public class NoteRepository : Repository<Note>, INoteRepository
{
    public NoteRepository(EcoleDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Note>> GetByEtudiantAsync(int etudiantId)
    {
        return await _dbSet.AsNoTracking()
            .Include(n => n.Cours)
            .Where(n => n.EtudiantId == etudiantId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Note>> GetByCoursAsync(int coursId)
    {
        return await _dbSet.AsNoTracking()
            .Include(n => n.Etudiant)
            .Where(n => n.CoursId == coursId)
            .ToListAsync();
    }
}
