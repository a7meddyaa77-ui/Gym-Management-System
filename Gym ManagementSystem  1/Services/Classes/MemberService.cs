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


        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if (!IsOldEnough) { Console.WriteLine("FAIL: age"); return false; }
            if (await _memberRepositoey.AnyAsync(m => m.Email == model.Email, ct)) { Console.WriteLine("FAIL: email"); return false; }
            if (await _memberRepositoey.AnyAsync(m => m.Phone == model.Phone, ct)) { Console.WriteLine("FAIL: phone"); return false; }
            var member = _mapper.Map<Member>(model);
            var result = await _memberRepositoey.AddAsync(member, ct) > 0;
            Console.WriteLine($"AddAsync result: {result}");
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepositoey.GetAllAsync(ct);
            //Mapping  => wait Auto mapper
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);

        }

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepositoey.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);
            if (member == null) { return null; }

            var ViewModel = _mapper.Map<MemberDetailsViewModelss>(member);
            var membership = member.Memberships.FirstOrDefault();

            if (membership is not null)
            ViewModel.MembershipStatus = membership.StartDate <= now ? "Active" : "Upcoming";
            return ViewModel;


        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepositoey.FristOrDefaultAsync(m => m.Id == memberId, ct: ct);
            return member is null ? null :_mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
             var member = await _memberRepositoey.FristOrDefaultAsync(m => m.Id == memberId, traking: true, ct: ct);
            if (member is null) return false;
            var now= DateTime.Now;
            if(await _membershipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > now, ct))
                  return false;
                return await _memberRepositoey.DeleteAsync(member, ct) > 0;
            
        }

        public async Task<bool> UpdateMemberDetailAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepositoey.FristOrDefaultAsync(m => m.Id == id, traking: true, ct: ct);
            if (member is null) return false;
            if (await _memberRepositoey.AnyAsync(m => m.Email == model.Email&& m.Id != id, ct)) { Console.WriteLine("FAIL: email"); return false; }
            if (await _memberRepositoey.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct)) { Console.WriteLine("FAIL: phone"); return false; }
            _mapper.Map(model, member);
           return await _memberRepositoey.UpdateAsync(ct) > 0;

        }
    }
}
