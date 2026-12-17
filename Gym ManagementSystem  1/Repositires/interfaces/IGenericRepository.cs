using Gym_ManagementSystem__1.Entitys;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.interfaces
{
    public interface IGenericRepository<TEntity> where TEntity:BaseEntity
    {
      Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct=default);

        Task<TEntity> GetByIdAsync(int id, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);

        Task<TEntity?> FristOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool traking = false, CancellationToken ct = default);

        Task<int> UpdateAsync( CancellationToken ct = default);

        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);

        Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken ct = default);


    }
}
