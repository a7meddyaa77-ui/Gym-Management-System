using Gym_ManagementSystem__1.ViewModels.Analytics;

namespace Gym_ManagementSystem__1.Services.InterFaces
{
    public interface IAnalyticservice
    {
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct);
        


    }
}
