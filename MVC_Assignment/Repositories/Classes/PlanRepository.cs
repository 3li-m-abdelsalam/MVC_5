using Microsoft.EntityFrameworkCore;
using MVC_Assignment.Contexts;
using MVC_Assignment.Entities;
using MVC_Assignment.Repositories.Interfaces;

namespace MVC_Assignment.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetById(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync(id, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                // Handle concurrency exception
                return 0; // or throw a custom exception, log the error, etc.
            }
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
