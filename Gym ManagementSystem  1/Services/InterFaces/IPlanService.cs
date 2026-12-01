using Gym_ManagementSystem__1.ViewModels.Plans;

namespace Gym_ManagementSystem__1.Services.InterFaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetPlanViewModelsAsync(CancellationToken ct = default);
        Task<UpdateViewModels?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default); 
        Task<bool> UpdatePlanAsync(int id,UpdateViewModels models, CancellationToken ct = default);
        Task<bool> ToogleActivationAsync(int planId, CancellationToken ct = default!);

    }
}
