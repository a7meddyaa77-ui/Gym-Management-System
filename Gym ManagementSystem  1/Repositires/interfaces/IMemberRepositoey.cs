using Gym_ManagementSystem__1.Entitys;

namespace Gym_ManagementSystem__1.Repositires.interfaces
{
    public interface IMemberRepositoey
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

    }
}
