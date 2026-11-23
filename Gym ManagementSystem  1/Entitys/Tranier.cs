using Gym_ManagementSystem__1.Entitys.Enums;

namespace Gym_ManagementSystem__1.Entitys
{
    public class Tranier: GymUser
    {
        public DateTime HireDate  {get; set;}
        public Specialities Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; } = new List<Session>();

    }
}
