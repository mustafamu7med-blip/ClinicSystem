using ClinicSystem.Entities;

namespace ClinicSystem.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity , TKey> where TEntity : BaseEntity<TKey> 
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);
        Task<int> AddAysnc(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAysnc(TEntity entity, CancellationToken ct = default);
        Task<int> DeleteAysnc(TEntity entity, CancellationToken ct = default);
    }
}
