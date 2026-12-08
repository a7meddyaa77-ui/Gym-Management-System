using Gym_ManagementSystem__1.DbContext;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_ManagementSystem__1.Repositires.Classes
{
    public class PlanRepositiray : IPlanReositiray
    {
        private readonly GymDbContext dbContext;

        public PlanRepositiray(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAync(Expression<Func<Plan, bool>>? predicate = null ,CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync();

        }

        public async Task<Plan?> GetPlanIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateConcurrencyException ex)
            {
                Console.WriteLine(ex);       
                return 0; ;
            }
        }
    } 
}

