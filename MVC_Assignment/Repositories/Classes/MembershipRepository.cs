using Microsoft.EntityFrameworkCore;
using MVC_Assignment.Contexts;
using MVC_Assignment.Entities;
using MVC_Assignment.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Assignment.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;
        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            return predicate is null ?
                await _dbContext.Memberships.Include(m => m.Member).Include(m => m.Plan).AsNoTracking().ToListAsync(ct) :
                await _dbContext.Memberships.Include(m => m.Member).Include(m => m.Plan).Where(predicate).AsNoTracking().ToListAsync(ct);
        }
    }
}
