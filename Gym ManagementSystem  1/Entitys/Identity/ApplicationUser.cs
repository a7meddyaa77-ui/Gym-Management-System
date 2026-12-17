using Microsoft.AspNetCore.Identity;
namespace Gym_ManagementSystem__1.Entitys.Identity

{
    public class ApplicationUser:IdentityUser
    {
        public string FristName { get; set; } = null!;
        public string LastName { get; set; }= null!;
    }
}
