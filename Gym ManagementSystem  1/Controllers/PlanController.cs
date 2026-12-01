using Gym_ManagementSystem__1.DbContext;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.Classes;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Gym_ManagementSystem__1.Services.InterFaces;
using Gym_ManagementSystem__1.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_ManagementSystem__1.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
           _planService = planService;
        }
       
        public async Task<IActionResult>Index()
        {
            var plans = await _planService.GetPlanViewModelsAsync();
            return View(plans);
        }
        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult>Edit(int id ,CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id,ct);
            if(plan is null)
            {
                TempData["ErrorMessage"] = "This plan Can not be Edited ";
                return RedirectToAction(nameof(Index));

            }
            return View(plan);

        }
        #endregion
        #region Post 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdateViewModels updatedplan ,
            CancellationToken ct )
        {
            if (!ModelState.IsValid) return View(updatedplan);
            var result = await _planService.UpdatePlanAsync(id, updatedplan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "This plan Updated Sucessfully ";
                return RedirectToAction(nameof(Index));

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Faild To Update");
                return View(updatedplan);


            }

        }
        public async Task<IActionResult> ToggleStatus (int id ,CancellationToken ct)
        {
            var result = await _planService.ToogleActivationAsync(id, ct);
            if (result)

                TempData["SuccessMessage"] = "plan Status Changed SuccwssFully";

            else
            {

                TempData["ErrorMessage"] = "Failed To change plan Status";
            }

            return RedirectToAction(nameof(Index));


        }
        

        #endregion
        #endregion
    }
}
