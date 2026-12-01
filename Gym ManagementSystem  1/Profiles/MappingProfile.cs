using AutoMapper;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.ViewModels.Members;
using Gym_ManagementSystem__1.Views.Traniers;

namespace Gym_ManagementSystem__1.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTranier();


        }
        private void MapMember()
        {
            // from Member To MemberViewModel 
            CreateMap<Member, MemberViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gendar.ToString()));

          


        }
        private void MapTranier()
        {
            CreateMap<Tranier, TranierViewModels>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gendar.ToString()));
           
        }
    }
}
