using AutoMapper;
using GymSystem.Entites;
using GymSystem.ViewModels.MembershipView;
using GymSystem.ViewModels.MemberView;
using GymSystem.ViewModels.PlanView;
using GymSystem.ViewModels.TrainerView;
using GymSystem.ViewModels.SessionView;
using GymSystem.Services.Interfaces;

namespace GymSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMembership();
            MapTrainer();
            MapSession();
            Plan();
        }
        private void Plan()
        {
            CreateMap<PlanViewModel, Plan>().ReverseMap();
            

        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, option => option.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, option => option.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Memberships.FirstOrDefault().Plan.Name))
                .ForMember(dest => dest.MemberShipStatus, options => options.MapFrom(src => src.Memberships.FirstOrDefault().Status))
                .ForMember(dest => dest.MemberShipStartDate, options => options.MapFrom(src => src.Memberships.FirstOrDefault().StartDate.ToString()))
                .ForMember(dest => dest.MemberShipEndDate, options => options.MapFrom(src => src.Memberships.FirstOrDefault().EndDate.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City

                }))
                .ForMember(dest => dest.DateOfBirth,
                     opt => opt.MapFrom(src =>
                     DateOnly.FromDateTime(src.DateOfBirth)));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, options => options.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                });
        }

        private void MapMembership()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(dest => dest.MemberName, options => options.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, options => options.MapFrom(src => src.Plan.Name));
          
            CreateMap<Member, MemberSelectViewModel>();

            CreateMap<Plan, PlanSelectViewModel>();
        }
        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Address,opt => opt.MapFrom(src =>$"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Gender, option => option.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, options => options.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
                .ForMember(dest => dest.sessions, options => options.MapFrom(src => src.Sessions))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => DateTime.Now));
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }))
                .ForMember(dest => dest.DateOfBirth,opt => opt.MapFrom(src =>DateOnly.FromDateTime(src.DateOfBirth)))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<Trainer, EditTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City));

            CreateMap<EditTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Name, options => options.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                });

        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerId,
                    options => options.MapFrom(src => src.TrainerID))
                .ForMember(dest => dest.TrainerName,
                    options => options.MapFrom(src => src.Trainer != null ? src.Trainer.Name : "Unknown"))
                .ForMember(dest => dest.Status,
                    options => options.MapFrom(src =>
                        src.StartDate > DateTime.Now ? "Upcoming" :
                        src.EndDate < DateTime.Now ? "Completed" : "Ongoing"));

            CreateMap<CreateSessionViewModel, Session>()
                .ForMember(dest => dest.TrainerID,
                    options => options.MapFrom(src => src.TrainerId))
                .ForMember(dest => dest.CreatedAt,
                    options => options.MapFrom(src => DateTime.Now));

            CreateMap<Session, EditSessionViewModel>()
                .ForMember(dest => dest.TrainerId,
                    options => options.MapFrom(src => src.TrainerID));

            CreateMap<EditSessionViewModel, Session>()
                .ForMember(dest => dest.TrainerID,
                    options => options.MapFrom(src => src.TrainerId))
                .ForMember(dest => dest.UpdatedAt,
                    options => options.MapFrom(src => DateTime.Now));

            CreateMap<Trainer, TrainerOptionViewModel>()
                .ForMember(dest => dest.Id,
                    options => options.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name,
                    options => options.MapFrom(src => src.Name));
        }
    }
}
