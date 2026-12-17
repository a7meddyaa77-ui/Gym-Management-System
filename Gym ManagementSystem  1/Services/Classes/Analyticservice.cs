//using AutoMapper.Execution;
//using Gym_ManagementSystem__1.Repositires.interfaces;
//using Gym_ManagementSystem__1.Services.InterFaces;
//using Gym_ManagementSystem__1.ViewModels.Analytics;
//using Member = Gym_ManagementSystem__1.Entitys.Member;
//namespace Gym_ManagementSystem__1.Services.Classes
//{
//    public class Analyticservice : IAnalyticservice
//    {
//        private readonly IGenericRepository<Member> _memberRepository;
//        private readonly IPlanReositiray _planReositiray;

//        public Analyticservice(IGenericRepository<Member> memberRepository
//            , IPlanReositiray planReositiray  )
//        {
//            _memberRepository = memberRepository;
//            _planReositiray = planReositiray;
//        }
//        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct)
//        {
//            var now = DateTime.Now;
//            var allPlans= await _planReositiray.GetAllAync(ct);
//            var activePlans = allPlans.Where(p => p.IsActive);
//            return new AnalyticsViewModel
//            {
//              TotalMembers = await _memberRepository.CountAsync(ct: ct),
//                ActiveMembers = await _memberRepository.CountAsync(m => m., ct),
//            };

//        }
//    }
//}
