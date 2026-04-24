using EcoleAPI.Domain.Entities;

namespace EcoleAPI.Application.Interfaces;

public interface IEtudiantRepository : IRepository<Etudiant>
{
    Task<Etudiant?> GetByEmailAsync(string email);
    Task<(IEnumerable<Etudiant> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
}
