using Gym_ManagementSystem__1.ViewModels.Memberships;


namespace Gym_ManagementSystem__1.Services.InterFaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDoenAsyn(CancellationToken ct = default);

        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDoenAsyn(CancellationToken ct = default);

        Task<bool> CreateMembershipAsync( CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default);




    }
}
