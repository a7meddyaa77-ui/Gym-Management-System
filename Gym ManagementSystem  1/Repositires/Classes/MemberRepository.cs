using Gym_ManagementSystem__1.DbContext;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.Classes
{
    public class MemberRepository : IMemberRepositoey
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
           _dbContext.Members.Add(entity);
            return await SaveAsync(ct);
        }

        public Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        =>    _dbContext.Members.AsNoTracking().AnyAsync(predicate, ct);

        public async Task<int> DeleteAsync(Member entity, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<Member?> FristOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool traking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = traking ? _dbContext.Members :
                 _dbContext.Members.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
          return  await _dbContext.Members.AsNoTracking().ToListAsync(cancellationToken: ct);
        }

        public async Task<Member> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
        => await _dbContext.Members.AsNoTracking()
            .Include(m => m.Memberships
            .Where(MP => MP.EndDate >= now)
            .OrderBy(MP => MP.EndDate)
            .Take(1))
            .ThenInclude(MP => MP.Plan)
            .FirstOrDefaultAsync(m => m.Id == id,  ct);

        public async  Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        #region HelperMethod 
        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);

            } 
            catch(DbUpdateException ex)
            {
               
                return 0;
            }
        }
      
        #endregion
    }
}
