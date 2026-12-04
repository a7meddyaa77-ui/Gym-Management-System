using AutoMapper;
using Gym_ManagementSystem__1.DbContext;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Gym_ManagementSystem__1.Services.InterFaces;
using Gym_ManagementSystem__1.Views.Traniers;

namespace Gym_ManagementSystem__1.Services.Classes
{
    public class TrainerServices : ITrainerService
    {
        private readonly ITrainerRepositry _trainerRepositry;
        private readonly IMapper _mapper;

        public TrainerServices(ITrainerRepositry trainerRepositry ,IMapper mapper)
        {
           _trainerRepositry = trainerRepositry;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TranierViewModels>> GetAllTranierAsync(CancellationToken ct = default)
        {
            var Traniers = await _trainerRepositry.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Tranier>, IEnumerable<TranierViewModels>>(Traniers);
        }

        public async Task<TrainerDetailsViewMOdel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
           var now = DateTime.UtcNow;
            var trainer = await _trainerRepositry.GetTrainerWithCurrentUocomingAsync(trainerId, now, ct);
            if (trainer == null) { return null; }
            var ViewModel = _mapper.Map<TrainerDetailsViewMOdel>(trainer);
            ViewModel.SessionCount = trainer.Sessions.Count(s => s.StartDate >= now);
            return ViewModel;
        }
    }
}
