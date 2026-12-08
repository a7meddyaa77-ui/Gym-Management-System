using AutoMapper;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.ViewModels.Members;
using Gym_ManagementSystem__1.ViewModels.Memberships;
using Gym_ManagementSystem__1.Views.Traniers;

namespace Gym_ManagementSystem__1.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTranier();
            MapMembership();


        }
        private void MapMember()
        {
            // from Member To MemberViewModel 
            CreateMap<Member, MemberViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gendar.ToString()));

            // from Member To MemberDetailsViewModel
            CreateMap<Member, MemberDetailsViewModelss>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gendar.ToString()))
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumbere} {src.Address.Street} {src.Address.City}"))
               .ForMember(d => d.PLanName, o => o.MapFrom(src => src.Memberships.Select(m => m.Plan.Name).FirstOrDefault()))
               .ForMember(d => d.MembershipStatus, o => o.Ignore())
                .ForMember(d => d.MembershipStartDate, o => o.MapFrom(src => src.Memberships.Any() ? src.Memberships.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate, o => o.MapFrom(src => src.Memberships.Any()
                ? src.Memberships.First().EndDate.ToShortDateString() : null));

            //from create memberviewmodel to member
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.Gendar, o => o.MapFrom(s => s.Gender))
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumbere = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumbere))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

            //from update memberviewmodel to membe
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D=>D.Name, o => o.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumbere = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });
        }
        
        private void MapTranier()
        {
            CreateMap<Tranier, TranierViewModels>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gendar.ToString()));
            
        }

        private void MapMembership()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
                
        }
    }
}
