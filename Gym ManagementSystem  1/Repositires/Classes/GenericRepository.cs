using Gym_ManagementSystem__1.DbContext;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly GymDbContext _dbContext;
        protected readonly Microsoft.EntityFrameworkCore.DbSet<TEntity> Set;
        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            Set = dbContext.Set<TEntity>();
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            await Set.AddAsync(entity, ct);
          
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        =>await Set.AnyAsync(predicate, ct);

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken ct = default)
       => predicate is null ? await Set.CountAsync(ct) :  await Set.CountAsync(predicate, ct);

        

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            Set.Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<TEntity?> FristOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool traking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = traking ? Set : Set.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
         IQueryable<TEntity> query = Set.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
       => await SaveAsync(ct);

        Task<TEntity> IGenericRepository<TEntity>.GetByIdAsync(int id, CancellationToken ct)
        => Set.FindAsync([id], ct).AsTask();

        #region HelperMethod 
        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {

                throw new Exception(ex.InnerException?.Message ??ex.Message);
            }
        }
        
        #endregion
    }
}
