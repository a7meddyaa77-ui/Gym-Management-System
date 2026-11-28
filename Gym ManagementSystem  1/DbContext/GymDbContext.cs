using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Gym_ManagementSystem__1.Entitys;
namespace Gym_ManagementSystem__1.DbContext
{
    public class GymDbContext : Microsoft.EntityFrameworkCore.DbContext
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

        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Tranier> Trainers { get; set; }
        public DbSet<MemberShip> MemberShips{ get; set; }
        public DbSet<Plan> Plans{ get; set; }
        public DbSet<Session> Sessions{ get; set; }
        

    }
}
