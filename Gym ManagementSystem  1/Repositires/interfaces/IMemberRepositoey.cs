using Gym_ManagementSystem__1.Entitys;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.interfaces
{
    public interface IMemberRepositoey : IGenericRepository<Member>
    {

        
        Task <Member> GetMemberWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default);
    }

}
