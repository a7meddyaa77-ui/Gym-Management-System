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
        public async Task<IEnumerator<TranierViewModels>> GetAllTranierAsync(CancellationToken ct = default)
        {
            var Traniers = await _trainerRepositry.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Tranier>, IEnumerable<TranierViewModels>>(Traniers);
        }
    }
}
