using Gym_ManagementSystem__1.Services.InterFaces;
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
        public async Task<IActionResult>Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMemberAsync(ct);
            return View(members);
        }
        #endregion
    }
}
