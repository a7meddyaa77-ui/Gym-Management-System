namespace Gym_ManagementSystem__1.Entitys
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description  { get; set; } = null!;
        public int DurationInDays { get; set; }
        public decimal Price{ get; set; } 
        public bool IsActive { get; set; }
        public ICollection<MemberShip> PlanSubscribtions { get; set; } = null!;

        

    }
}
