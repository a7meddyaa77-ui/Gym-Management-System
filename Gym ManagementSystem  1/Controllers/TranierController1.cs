using Gym_ManagementSystem__1.Services.Classes;
using Gym_ManagementSystem__1.Services.InterFaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_ManagementSystem__1.Controllers
{
    public class TranierController1 : Controller
    {
        private readonly ITrainerService _trainerService;

        public TranierController1(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        public async Task< IActionResult> Train(CancellationToken ct)
        {
            var Traniers = await _trainerService.GetAllTranierAsync(ct);

            return View(Traniers);
        }
        #region TrainerDetails
        public async Task<IActionResult> TranierDetails(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "trainer not found.";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }
        #endregion
    }
}
