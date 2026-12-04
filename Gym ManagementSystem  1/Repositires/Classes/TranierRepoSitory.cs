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
            return await _dbContext.Trainers
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Tranier?> GetTrainerWithCurrentUocomingAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Trainers
                .AsNoTracking()
                .Include(t => t.Sessions)
                .Where(t => t.Sessions.Any(s => s.StartDate >= now))
                .OrderBy(t => t.Sessions.Min(s => s.StartDate))
                .FirstOrDefaultAsync(t => t.Id == id, ct);
        }

       
    }
}
