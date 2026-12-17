using Microsoft.Identity.Client;
using MVC_Assignment.Entities;
using MVC_Assignment.ViewModels.Memberships;
using System.Linq.Expressions;

namespace MVC_Assignment.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
