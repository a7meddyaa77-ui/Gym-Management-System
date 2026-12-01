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
        public async Task< IActionResult> Index(CancellationToken ct)
        {
            var Traniers = await _trainerService.GetAllTranierAsync(ct);

            return View(Traniers);
        }
    }
}
