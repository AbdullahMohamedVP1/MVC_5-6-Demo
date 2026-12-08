using AutoMapper;
using MVC_Demo_S04.Entites;
using MVC_Demo_S04.ViewModels.Members;
using MVC_Demo_S04.ViewModels.Memberships;
using MVC_Demo_S04.ViewModels.Trainers;

namespace MVC_Demo_S04.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Create: CreateMemberViewModel -> Member
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));

            // Edit (GET): Member -> UpdateMemberViewModel
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            // Edit (POST): UpdateMemberViewModel -> existing Member
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));

            // Dropdowns
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();

            // Trainer
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));
        }
    }
}