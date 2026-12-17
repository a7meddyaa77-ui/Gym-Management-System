using Gym_ManagementSystem__1.Entitys.Identity;
using Microsoft.AspNetCore.Identity;

namespace Gym_ManagementSystem__1.DataSeeding
{
    public static class IdentityDataseeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager,UserManager<ApplicationUser>userManager,ILogger logger)
        {
            if(!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            if(!userManager.Users.Any())
            {
                var superAdminUser = new ApplicationUser
                {
                    FristName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "01111111111"
                };
                var admin = new ApplicationUser
                {
                    FristName = "Front",
                    LastName = "desk",
                    UserName = "FrontDesk",
                    Email = "Desk@gym.com",
                    PhoneNumber = "01211011111"
                };
                var retsult = await userManager.CreateAsync(superAdminUser, "P@ssw0rd");
               if(retsult.Succeeded)
                    await userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");

                 retsult = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (retsult.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");

                logger.LogInformation("Seeded Idetity Users ");

               


            }
        }
    }
}
