using Gym_ManagementSystem__1.DbContext;
using Gym_ManagementSystem__1.Entitys;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_ManagementSystem__1.Repositires.Classes
{
    public class TranierRepoSitory : ITrainerRepositry
    {
        private readonly GymDbContext _dbContext;

        public TranierRepoSitory(GymDbContext dbContext)
        {
           _dbContext = dbContext;
        }
        public async Task<IEnumerable<Tranier>> GetAllAsync(CancellationToken ct = default)
        {
            await _dbContext.Members.AsNoTracking().ToListAsync(cancellationToken: ct);
        }
    }
}
