using Gym_ManagementSystem__1.DbContext;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.Classes
{
    public class MemberRepository :GenericRepository<Member> , IMemberRepositoey
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
        => await _dbContext.Members.AsNoTracking()
            .Include(m => m.Memberships
            .Where(MP => MP.EndDate >= now)
            .OrderBy(MP => MP.EndDate)
            .Take(1))
            .ThenInclude(MP => MP.Plan)
            .FirstOrDefaultAsync(m => m.Id == id,  ct);

       
        
    }
}
