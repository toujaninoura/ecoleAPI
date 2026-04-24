using EcoleAPI.Application.Interfaces;
using EcoleAPI.Domain.Entities;
using EcoleAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EcoleAPI.Infrastructure.Repositories;

public class CoursRepository : Repository<Cours>, ICoursRepository
{
    public CoursRepository(EcoleDbContext context) : base(context)
    {
    }

    public async Task<Cours?> GetWithProfesseurAsync(int id)
    {
        return await _dbSet.AsNoTracking()
            .Include(c => c.Professeur)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<(IEnumerable<Cours> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var query = _dbSet.AsNoTracking()
            .Include(c => c.Professeur)
            .OrderBy(c => c.Titre);
        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }
}
