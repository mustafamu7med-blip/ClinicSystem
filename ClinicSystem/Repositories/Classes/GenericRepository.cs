using ClinicSystem.Context;
using ClinicSystem.Entities;
using ClinicSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Repositories.Classes
{
    public class GenericRepository<TEntity, TKey>(ClinicDbContext dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }
        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FindAsync(id, ct);
        }
        public async Task<int> AddAysnc(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Add(entity);
            return await SaveChanges(ct);
        }
        public async Task<int> UpdateAysnc(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Update(entity);
            return await SaveChanges(ct);
        }
        public async Task<int> DeleteAysnc(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Remove(entity);
            return await SaveChanges(ct);
        }

        private async Task<int> SaveChanges(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return 0;
            }
        }



    }
}
