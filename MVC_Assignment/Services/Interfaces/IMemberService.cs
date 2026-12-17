using MVC_Assignment.Entities;
using MVC_Assignment.ViewModels.Member;

namespace MVC_Assignment.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync (int id, UpdateMemberViewModel member, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
    }
}
