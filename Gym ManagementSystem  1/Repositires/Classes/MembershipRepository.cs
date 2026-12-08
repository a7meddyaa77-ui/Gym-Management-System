using Gym_ManagementSystem__1.DbContext;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.Classes
{
    public class MembershipRepository :GenericRepository<MemberShip>,IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.Where(m => m.MemberId == memberId && m.EndDate > now)
                   .MaxAsync(m => (DateTime?)m.EndDate,ct);
        }

        public async Task<List<MemberShip>> GetMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking()
                .Include(MP => MP.Member)
                .Include(MP => MP.Plan);

            if(predicate is not null) query = query.Where(predicate);
            return await query.OrderBy(MP=>MP.StartDate).ToListAsync(ct);
                
        }

       
    }
}
