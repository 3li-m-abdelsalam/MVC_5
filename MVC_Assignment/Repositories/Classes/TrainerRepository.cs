using MVC_Assignment.Entities;
using MVC_Assignment.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Assignment.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        public Task<int> AddAsync(Trainer entity, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteAsync(Trainer entity, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool includeRelated = false, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
