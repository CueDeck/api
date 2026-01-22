using Entities;
using Shared;

namespace Repositories.Interfaces
{
    public interface ISpectacleRepository : IGenericRepository<SpectacleEntity>
    {
        // CRUD de base pour Spectacle
        Task<IEnumerable<SpectacleEntity>> GetAllAsync();
        Task<SpectacleEntity?> GetByIdAsync(long id);
        Task<SpectacleEntity> AddAsync(string name);
        Task UpdateNameAsync(long id, string name);
        Task DeleteAsync(long id);

        // Gestion des fixtures associées au spectacle
        Task<IEnumerable<SpectacleFixtureEntity>> GetFixturesBySpectacleIdAsync(long spectacleId);
        Task<SpectacleEntity?> GetByIdWithRelations(long id);
    }
}
