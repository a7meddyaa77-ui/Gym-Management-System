using Gym_ManagementSystem__1.Entitys;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.interfaces
{
    public interface IMembershipRepository:IGenericRepository<MemberShip>
    {
        Task<List<MemberShip>>GetMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null,CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);

    }
}
