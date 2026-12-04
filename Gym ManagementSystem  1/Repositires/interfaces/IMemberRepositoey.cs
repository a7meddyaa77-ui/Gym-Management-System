using Gym_ManagementSystem__1.Entitys;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.interfaces
{
    public interface IMemberRepositoey
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        
        Task <Member> GetMemberWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default);

        Task<int> AddAsync(Member entity, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);

        Task<int> UpdateAsync( CancellationToken ct = default);
        Task<Member?> FristOrDefaultAsync (Expression<Func<Member, bool>> predicate,bool traking=false, CancellationToken ct = default);   

        Task<int> DeleteAsync(Member entity, CancellationToken ct = default);


    }

}
