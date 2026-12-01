using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Entitys.Enums;
using System.Drawing;

namespace Gym_ManagementSystem__1.Views.Traniers
{
    public class TranierViewModels
    {
        public int Id { get; set; }
        public string Name { get; set; } =default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; } = default!;

        public Address address { get; set; } = new Address(); 

        public DateTime DateOfBirth { get; set; }
        public DateTime HireDate { get; set; }
        public Specialities specialities { get; set; }

    }
}
