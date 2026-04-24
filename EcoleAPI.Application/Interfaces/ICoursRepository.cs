using EcoleAPI.Domain.Entities;

namespace EcoleAPI.Application.Interfaces;

public interface ICoursRepository : IRepository<Cours>
{
    Task<Cours?> GetWithProfesseurAsync(int id);
    Task<(IEnumerable<Cours> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
}
