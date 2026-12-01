using Gym_ManagementSystem__1.Views.Traniers;

namespace Gym_ManagementSystem__1.Services.InterFaces
{
   
    public interface ITrainerService
    {
        Task<IEnumerator<TranierViewModels>> GetAllTranierAsync(CancellationToken ct = default);


    }
}
