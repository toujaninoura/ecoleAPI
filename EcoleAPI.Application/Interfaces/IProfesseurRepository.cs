using EcoleAPI.Domain.Entities;

namespace EcoleAPI.Application.Interfaces;

public interface IProfesseurRepository : IRepository<Professeur>
{
    Task<Professeur?> GetByEmailAsync(string email);
    Task<(IEnumerable<Professeur> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
}
