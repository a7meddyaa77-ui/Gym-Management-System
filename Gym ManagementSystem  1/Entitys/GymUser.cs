using Gym_ManagementSystem__1.Entitys.Enums;
namespace Gym_ManagementSystem__1.Entitys

{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        
        public DateOnly DateOfBirth { get; set; }
        public Gendar Gendar { get; set; }
        public Address Address { get; set; } = null!;
    }
}
