using AutoMapper;
using MVC_Assignment.Entities;
using MVC_Assignment.Repositories.Interfaces;
using MVC_Assignment.Services.Interfaces;
using MVC_Assignment.ViewModels.Member;

namespace MVC_Assignment.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMembershipRepository membershipRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default)
        {

            if (_memberRepository.AnyAsync(m => m.Email == member.Email, ct).Result)
            {
                return false; // Email already exists
            }
            if (_memberRepository.AnyAsync(m => m.Phone == member.Phone, ct).Result)
            {
                return false; // Phone number already exists
            }

            // Mapping CreateMemberViewModel to Member entity
            //var newMember = new Member
            //{
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender,
            //    DateOfBirth = member.DateOfBirth,
            //    Address = new Address
            //    {
            //        BuildingNumber = member.BuildingNumber,
            //        Street = member.Street,
            //        City = member.City
            //    }

            //};

            var newMember = _mapper.Map<Member>(member);

            return await _memberRepository.AddAsync(newMember, ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (member is null) return false;

            var flag = await _membershipRepository.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct);
            if (flag) return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            //var MemberViewModels = members.Select(m => new MemberViewModel
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender = m.Gender.ToString()
            //});

            var MemberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return MemberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);

            // Manual Mapping
            if (member == null) return null;

            //var memberDetailsViewModel = new MemberDetailsViewModel
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
            //    Address = member.Address.ToString()
            //};

            var memberDetailsViewModel = _mapper.Map<MemberDetailsViewModel>(member);

            return memberDetailsViewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, ct: ct);
            if (member is null) return null;

            // Mapping
            //var memberViewModel = new UpdateMemberViewModel
            //{
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    BuildingNumber = member.Address.BuildingNumber,
            //    Street = member.Address.Street,
            //    City = member.Address.City
            //};

            var memberViewModel = _mapper.Map<UpdateMemberViewModel>(member);

            return memberViewModel;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel UpdateMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, true, ct: ct);
            if (member is null) return false;

            if (await _memberRepository.AnyAsync(M => M.Email == member.Email && M.Id != id, ct)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == member.Phone && M.Id != id, ct)) return false;

            //member.Email = UpdateMember.Email;
            //member.Phone = UpdateMember.Phone;
            //member.Address.BuildingNumber = UpdateMember.BuildingNumber;
            //member.Address.Street = UpdateMember.Street;
            //member.Address.City = UpdateMember.City;

            _mapper.Map(UpdateMember, member);

            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }
}
