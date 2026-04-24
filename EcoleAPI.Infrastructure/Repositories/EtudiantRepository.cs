using EcoleAPI.Application.Interfaces;
using EcoleAPI.Domain.Entities;
using EcoleAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EcoleAPI.Infrastructure.Repositories;

public class EtudiantRepository : Repository<Etudiant>, IEtudiantRepository
{
    public EtudiantRepository(EcoleDbContext context) : base(context)
    {
    }

    public async Task<Etudiant?> GetByEmailAsync(string email)
    {
        return await _dbSet.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Email == email);
    }

    public async Task<(IEnumerable<Etudiant> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var query = _dbSet.AsNoTracking().OrderBy(e => e.Nom).ThenBy(e => e.Prenom);
        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }
}
