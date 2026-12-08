using Gym_ManagementSystem__1.Services.InterFaces;
using Gym_ManagementSystem__1.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_ManagementSystem__1.Controllers
{
   
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        => View(await _memberShipService.GetAllMembershipAsync(ct));

        #region create
        [HttpGet]
        public async Task<IActionResult> Create(int? Memberid ,CancellationToken ct = default)
        {
            await PopulateDropDownsAsync(ct);
            return View(new CreateMemberShipViewModel {MemberId=Memberid??0,StartDate=DateTime.Today });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct = default)

        {
            if(ModelState.IsValid)
            {
                var result = await _memberShipService.CreateMembershipAsync(model, ct);
                if(result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, $"Can't create membership. PlanId={model.PlanId}, MemberId={model.MemberId}");
            }
            await PopulateDropDownsAsync(ct);
            return View(model);
        }
        #endregion
        private async Task PopulateDropDownsAsync(CancellationToken ct )
        {
            ViewBag.Members = new SelectList (await _memberShipService.GetMembersForDropDoenAsyn(ct),"Id","Name");
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDoenAsyn(ct), "Id", "Name");

        }

        #region Cancel
        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct )
        {
            var result = await _memberShipService.CancelMembershipAsync(memberId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership cancelled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership.";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
