using AutoMapper;
using MVC_Assignment.Repositories.Interfaces;
using MVC_Assignment.Services.Interfaces;
using MVC_Assignment.ViewModels.Memberships;

namespace MVC_Assignment.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            
            //AutoMapper
            var membershipsViewModels = _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

            return membershipsViewModels;

        }
    }
}
