using Gym_ManagementSystem__1.ViewModels.Members;

namespace Gym_ManagementSystem__1.Services.InterFaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
    }
}
