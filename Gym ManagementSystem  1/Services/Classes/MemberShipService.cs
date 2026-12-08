using AutoMapper;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.Classes;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Gym_ManagementSystem__1.Services.InterFaces;
using Gym_ManagementSystem__1.ViewModels.Memberships;

namespace Gym_ManagementSystem__1.Services.Classes
{
    public class MemberShipService: IMemberShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IPlanReositiray _planReositiray;
        private readonly IMemberRepositoey _memberRepositoey;
        private readonly IMapper _mapper;

        public MemberShipService(IMembershipRepository membershipRepository,IPlanReositiray planReositiray,IMemberRepositoey memberRepositoey,IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _planReositiray = planReositiray;
            _memberRepositoey = memberRepositoey;
            _mapper = mapper;
        }

       

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _membershipRepository.FristOrDefaultAsync(m => m.Id == membershipId && m.EndDate > now, traking: true, ct: ct);
            if (membership is null) return false;
            int affected;
            if (membership.StartDate > now)
            {
                affected = await _membershipRepository.DeleteAsync(membership, ct);
            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
                affected = await _membershipRepository.UpdateAsync(ct);
            }
            return affected > 0;
        }

        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
           
           
            if (!await _memberRepositoey.AnyAsync(m => m.Id == model.MemberId, ct)) return false;
            var Plan = await _planReositiray.GetPlanIdAsync(model.PlanId, ct);
            if(Plan is null || !Plan.IsActive) return false;
            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;
            if(startDate.Date<now.Date)
                return false;

            var LatestEndDate = await _membershipRepository.GetLatestEndDateAsync(model.MemberId, now ,ct);
            if (LatestEndDate.HasValue && startDate < LatestEndDate.Value)
                startDate = LatestEndDate.Value;
            var entity=new MemberShip
            {
                MemberId=model.MemberId,
                PlanId=model.PlanId,
                CreatedAt=now,
                StartDate=startDate,
                EndDate=startDate.AddDays(Plan.DurationInDays)
            };
            return await _membershipRepository.AddAsync(entity, ct)>0;
        }
        
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetMemberShipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDoenAsyn(CancellationToken ct = default)
        {
           var now=DateTime.Now;
            var members =await _memberRepositoey.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDoenAsyn(CancellationToken ct = default)
        {
            var Plans = await _planReositiray.GetAllAync(Plans=> Plans.IsActive,ct);
                return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(Plans.Where(p=>p.IsActive));
           
        }
    }
}
