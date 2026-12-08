using Gym_ManagementSystem__1.Entitys;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.interfaces
{
    public interface IPlanReositiray
    {
        Task<IEnumerable<Plan>> GetAllAync(Expression<Func<Plan, bool>>? predicate = null, CancellationToken ct = default);
        Task<Plan?> GetPlanIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
