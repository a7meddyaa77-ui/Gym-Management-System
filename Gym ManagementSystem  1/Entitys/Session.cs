namespace Gym_ManagementSystem__1.Entitys
{
    public class Session :BaseEntity
    {
        public string Description { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public int TranierId { get; set; }
        public Tranier Tranier { get; set;} = null!;


    }
}
