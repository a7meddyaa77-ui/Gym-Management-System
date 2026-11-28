using Gym_ManagementSystem__1.DbContext;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.Classes;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Gym_ManagementSystem__1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_ManagementSystem__1.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanReositiray _PlanRepositiray;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanReositiray PlanRepositiray,IMembershipRepository membershipRepository)
        {
            _PlanRepositiray = PlanRepositiray;
           _membershipRepository = membershipRepository;
        }
       
        public async Task<IActionResult>Index()
        {
            var plans = await _PlanRepositiray.GetAllAync();
            //Manual mapping
            var planviewModels = plans.Select(p => new PlanViewModel
            {

                Id=p.Id,
                Description=p.Description,
                IsActive=p.IsActive,
                DurationInDays=p.DurationInDays,
               
                Name=p.Name,
                Price=p.Price,

            });
            return View(planviewModels);

        }
        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult>Edit(int id ,CancellationToken ct)
        {
            var plan = await _PlanRepositiray.GetPlanIdAsync(id, ct);
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"]="This Plan Can Be Edited";
                return RedirectToAction(nameof(Index));
            }
            var HasCurrentMembershipAsync =
                await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if(HasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Can Be Edited";
                return RedirectToAction(nameof(Index));
            }
            //To Be continue 
            var ViewModel = new UpdateViewModels()
            { 
            PlanName=plan.Name,
            Description=plan.Description,
            DurationDays=plan.DurationInDays,
            Price=plan.Price
            };
            return View(ViewModel);

        }
        #endregion
        #region Post 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdateViewModels updatedplan ,
            CancellationToken ct )
        {
            if (!ModelState.IsValid) return View(updatedplan);
            var plan = await _PlanRepositiray.GetPlanIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can Be Edited";
                return RedirectToAction(nameof(Index));
            }
            var HasCurrentMembershipAsync =
                await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Can Be Edited";
                return RedirectToAction(nameof(Index));
            }
            //Modification 
            plan.Description = updatedplan.Description;
            plan.Price = updatedplan.Price;
            plan.DurationInDays = updatedplan.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            var result = await _PlanRepositiray.UpdateAsync(ct) > 0;
            if(result)
            {
                TempData["SucessMessage"] = " Plan Updated Sucessfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed to update ");
                return View(updatedplan);
            }

        }

        #endregion
        #endregion
    }
}
