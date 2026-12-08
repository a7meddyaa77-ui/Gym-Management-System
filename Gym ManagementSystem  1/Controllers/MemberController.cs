using Gym_ManagementSystem__1.Services.Classes;
using Gym_ManagementSystem__1.Services.InterFaces;
using Gym_ManagementSystem__1.ViewModels.Members;
using Gym_ManagementSystem__1.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace Gym_ManagementSystem__1.Controllers
{
  
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        #region GetallMemners
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllMemberAsync();
            return View(members);
        }
        #endregion
        #region MemberDetails
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "A Member with the same email or phone number already exists or Is not old enough");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created Successfully.";
            return RedirectToAction(nameof(Index));


        }
        #endregion
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.UpdateMemberDetailAsync(id,model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No Changes were saved");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
       // [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully.";
                

            }
            else
            {
                TempData["ErrorMessage"] = "Member cannot be deleted .";
                
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
