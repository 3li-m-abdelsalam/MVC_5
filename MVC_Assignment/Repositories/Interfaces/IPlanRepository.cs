using MVC_Assignment.Entities;

namespace MVC_Assignment.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);
        Task<Plan?> GetById(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}

