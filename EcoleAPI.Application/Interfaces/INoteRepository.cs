using EcoleAPI.Domain.Entities;

namespace EcoleAPI.Application.Interfaces;

public interface INoteRepository : IRepository<Note>
{
    Task<IEnumerable<Note>> GetByEtudiantAsync(int etudiantId);
    Task<IEnumerable<Note>> GetByCoursAsync(int coursId);
}
