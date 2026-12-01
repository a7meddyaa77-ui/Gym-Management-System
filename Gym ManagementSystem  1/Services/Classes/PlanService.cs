using Gym_ManagementSystem__1.Repositires.Classes;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Gym_ManagementSystem__1.Services.InterFaces;
using Gym_ManagementSystem__1.ViewModels.Plans;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Gym_ManagementSystem__1.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanReositiray _planReositiray;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanReositiray planReositiray , IMembershipRepository membershipRepository)
        {
           _planReositiray= planReositiray;
            _membershipRepository = membershipRepository;
        }
        public async Task<UpdateViewModels?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planReositiray.GetPlanIdAsync(planId, ct);
            if (plan is null || !plan.IsActive) return null;


            if (await HasCurrentMembershipsAsync(planId, ct)) return null;


            
            //To Be continue 
            return  new UpdateViewModels()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationInDays,
                Price = plan.Price
            };
           
        }

        public async Task<IEnumerable<PlanViewModel>> GetPlanViewModelsAsync(CancellationToken ct = default)
        {
            var plans = await _planReositiray.GetAllAync(ct: ct);
            return plans.Select(p => new PlanViewModel
            { Id=p.Id,
            Name=p.Name,
            Description=p.Description,
            DurationInDays=p.DurationInDays,
            Price=p.Price,
                IsActive =p.IsActive
            }).OrderBy(p=>p.DurationInDays);


        }

        public async Task<bool> ToogleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planReositiray.GetPlanIdAsync(planId, ct);
            if (plan is null)
            {
                Console.WriteLine("Plan not found");
                return false;
            }

            if (plan.IsActive)
            {
                var hasMembers = await HasCurrentMembershipsAsync(planId, ct);

                Console.WriteLine($"Plan Is Active: {plan.IsActive}");
                Console.WriteLine($"Has Current Memberships: {hasMembers}");

                if (hasMembers)
                {
                    Console.WriteLine("Cannot deactivate: Current memberships exist");
                    return false;
                }
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planReositiray.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdateViewModels models, CancellationToken ct = default)
        {
            var plan = await _planReositiray.GetPlanIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return false;
            if (await HasCurrentMembershipsAsync(id, ct)) return false;
            plan.Description = models.Description;
            plan.Price = models.Price;
            plan.DurationInDays = models.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            return await _planReositiray.UpdateAsync(ct) > 0;

        }

        #region HelperMethod 
        private Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct)
        {
            var now = DateTime.Now;
           return _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
        }
        #endregion
    }
}
