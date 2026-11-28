using Gym_ManagementSystem__1.Entitys;

namespace Gym_ManagementSystem__1.Repositires.interfaces
{
    public interface IPlanReositiray
    {
        Task<IEnumerable<Plan>> GetAllAync(CancellationToken ct = default);
        Task<Plan?> GetPlanIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
