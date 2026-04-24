using EcoleAPI.Application.Interfaces;
using EcoleAPI.Domain.Entities;
using EcoleAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EcoleAPI.Infrastructure.Repositories;

public class ProfesseurRepository : Repository<Professeur>, IProfesseurRepository
{
    public ProfesseurRepository(EcoleDbContext context) : base(context)
    {
    }

    public async Task<Professeur?> GetByEmailAsync(string email)
    {
        return await _dbSet.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Email == email);
    }

    public async Task<(IEnumerable<Professeur> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var query = _dbSet.AsNoTracking().OrderBy(p => p.Nom).ThenBy(p => p.Prenom);
        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }
}
