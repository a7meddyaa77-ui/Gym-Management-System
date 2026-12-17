using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Entitys.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace Gym_ManagementSystem__1.DbContext
{
    public class GymDbContext : IdentityDbContext<ApplicationUser>
    {
        public GymDbContext(DbContextOptions<GymDbContext> options):base(options)
        {

           
        }
        //override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymDb;Trusted_Connection=True;TrustServerCertificate=True;");
        //}
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);

        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Tranier> Trainers { get; set; }
        public DbSet<MemberShip> MemberShips{ get; set; }
        public DbSet<Plan> Plans{ get; set; }
        public DbSet<Session> Sessions{ get; set; }
        

    }
}
