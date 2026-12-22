using ClinicSystem.Context;
using ClinicSystem.Entities;
using ClinicSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync(ct);
        }
        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Update(entity);
            return await dbContext.SaveChangesAsync(ct);
        }
        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync(exp, ct);
        }
    }
}
