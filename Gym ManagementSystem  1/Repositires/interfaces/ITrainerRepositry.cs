using Gym_ManagementSystem__1.Entitys;

namespace Gym_ManagementSystem__1.Repositires.interfaces
{
    public interface ITrainerRepositry
    {
        Task<IEnumerable<Tranier>> GetAllAsync(CancellationToken ct = default);

        Task<Tranier?> GetTrainerWithCurrentUocomingAsync(int id, DateTime now, CancellationToken ct = default);
    }
}
