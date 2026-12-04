using Gym_ManagementSystem__1.ViewModels.Members;

namespace Gym_ManagementSystem__1.Services.InterFaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberViewModel?> GetMemberDetailsAsync(int memberId , CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model , CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);
        Task<bool> UpdateMemberDetailAsync(int id,UpdateMemberViewModel model, CancellationToken ct = default);

        Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default);
        
    }
}
