using Gym_ManagementSystem__1.Views.Traniers;

namespace Gym_ManagementSystem__1.Services.InterFaces
{
   
    public interface ITrainerService
    {
        Task<IEnumerable<TranierViewModels>> GetAllTranierAsync(CancellationToken ct = default);

        Task<TrainerDetailsViewMOdel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default);

    }
}
