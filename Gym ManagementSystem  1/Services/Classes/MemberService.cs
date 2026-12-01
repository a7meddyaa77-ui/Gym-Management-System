using AutoMapper;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Gym_ManagementSystem__1.Services.InterFaces;
using Gym_ManagementSystem__1.ViewModels.Members;

namespace Gym_ManagementSystem__1.Services.Classes
{
    public class MemberService : IMemberService 
    {
        private readonly IMemberRepositoey _memberRepositoey;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepositoey memberRepositoey , IMembershipRepository membershipRepository ,IMapper mapper)
        {
            _memberRepositoey = memberRepositoey;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepositoey.GetAllAsync(ct);
            //Mapping  => wait Auto mapper
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);

        }
    }
}
