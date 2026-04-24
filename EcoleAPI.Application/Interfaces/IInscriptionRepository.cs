using EcoleAPI.Domain.Entities;

namespace EcoleAPI.Application.Interfaces;

public interface IInscriptionRepository : IRepository<Inscription>
{
    Task<bool> ExistsAsync(int etudiantId, int coursId);
    Task<IEnumerable<Inscription>> GetByEtudiantAsync(int etudiantId);
    Task<IEnumerable<Inscription>> GetByCoursAsync(int coursId);
}
