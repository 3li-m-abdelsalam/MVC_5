using AutoMapper;
using AutoMapper.Execution;
using MVC_Assignment.Entities;
using MVC_Assignment.ViewModels.Member;
using MVC_Assignment.ViewModels.Memberships;

namespace MVC_Assignment.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMembership();
        }

        private void MapMember()
        {
            CreateMap<MVC_Assignment.Entities.Member, MemberViewModel>()
                .ForMember(D => D.Gender,
                    opt => opt.MapFrom(S => S.Gender.ToString()));

            CreateMap<MVC_Assignment.Entities.Member, MemberDetailsViewModel>()
                .ForMember(D => D.Gender,
                    opt => opt.MapFrom(S => S.Gender.ToString()))

                .ForMember(D => D.Address,
                    opt => opt.MapFrom(S => S.Address != null ? S.Address.ToString() : null))

                .ForMember(D => D.DateOfBirth,
                    opt => opt.MapFrom(S => S.DateOfBirth.ToString("yyyy-MM-dd")))

                .ForMember(D => D.PlanName,
                    opt => opt.MapFrom(S =>
                        S.Memberships != null &&
                        S.Memberships.Any() &&
                        S.Memberships.First().Plan != null
                            ? S.Memberships.First().Plan.Name
                            : null))

                .ForMember(D => D.MembershipStatus,
                    opt => opt.MapFrom(S =>
                        S.Memberships != null && S.Memberships.Any()
                            ? S.Memberships.First().Status.ToString()
                            : null))

                .ForMember(D => D.MembershipStartDate,
                    opt => opt.MapFrom(S =>
                        S.Memberships != null && S.Memberships.Any()
                            ? S.Memberships.First().StartDate.ToString("yyyy-MM-dd")
                            : null))

                .ForMember(D => D.MembershipEndDate,
                    opt => opt.MapFrom(S =>
                        S.Memberships != null && S.Memberships.Any()
                            ? S.Memberships.First().EndDate.ToString("yyyy-MM-dd")
                            : null));

            CreateMap<MVC_Assignment.Entities.Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber,
                    opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.Street,
                    opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.City,
                    opt => opt.MapFrom(S => S.Address.City));

            CreateMap<CreateMemberViewModel, MVC_Assignment.Entities.Member>()
                .ForMember(D => D.Address,
                    opt => opt.MapFrom(S => new Address
                    {
                        BuildingNumber = S.BuildingNumber,
                        Street = S.Street,
                        City = S.City
                    }));

            CreateMap<UpdateMemberViewModel, MVC_Assignment.Entities.Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });
        }
        
        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(D => D.MemberName,
                    opt => opt.MapFrom(S => S.Member != null ? S.Member.Name : null))
                .ForMember(D => D.PlanName,
                    opt => opt.MapFrom(S => S.Plan != null ? S.Plan.Name : null));
        }
    }
}