using Gym_ManagementSystem__1.Entitys;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
