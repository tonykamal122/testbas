using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymMangementBLL.ViewModels.MemberViewModels;
using GymMangementBLL.ViewModels.PlanViewModels;
using GymMangementBLL.ViewModels.SessionViewModels;
using GymMangementBLL.ViewModels.TrainerViewModels;
using GymMangementDAL.Entities;

namespace GymMangementBLL
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            //create Maps For Session
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.TrainerSession.Name))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.SessionCategory.CategoryName))
                .ForMember(dest => dest.AvaliableSlots, opt => opt.Ignore());

            CreateMap<Session, CreateMemberViewModel>();

            CreateMap<UpdateSessionViewModel, Session>().ReverseMap();

             CreateMap<Trainer, TrainerSessionViewModel>();
            CreateMap<Category, CategorySessionViewModel>()
                        .ForMember(dst => dst.Name , options => options.MapFrom(src => src.CategoryName));

            //creeat Maps For Plan
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));

            CreateMap<UpdatePlanViewModel, Plan>()
           .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.PlanName))
           .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));


            //create Maps For Trainer

            CreateMap<Trainer, TrainerViewModel>();

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.City} - {src.Address.Street} ")).ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Specialties));


            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                        .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now))
                        .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                        {
                            BuildingNumber = src.BuildingNumber,
                            City = src.City,
                            Street = src.Street
                        }));

            CreateMap<CreateTrainerViewModel, Trainer>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                BuildingNumber = src.BuildingNumber,
                City = src.City,
                Street = src.Street
            }))
            .ForMember(dest => dest.Sessions, opt => opt.MapFrom(src => new List<Session>()))
            .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialty));
            CreateMap<Trainer, TrainerViewModel>()
                    .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Specialties));
            //create Maps For Member
            CreateMap<CreateMemberViewModel, Member>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                BuildingNumber = src.BuildingNumber,
                City = src.City,
                Street = src.Street
            }))
            .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => new HealthRecord
            {
                Height = src.HealthRecordViewModel.Height,
                Width = src.HealthRecordViewModel.Width,
                BloodType = src.HealthRecordViewModel.BloodType,
                Note = src.HealthRecordViewModel.Note
            }));

            CreateMap<HealthRecord, HealthRecordViewModel>();
            CreateMap<HealthRecordViewModel, HealthRecord>();

            CreateMap<Member, MemberViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                $"{src.Address.BuildingNumber} - {src.Address.City} - {src.Address.Street}"));

            CreateMap<Member, MemberToUpdateViewModel>()
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<MemberToUpdateViewModel, Member>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                BuildingNumber = src.BuildingNumber,
                City = src.City,
                Street = src.Street
            }))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));
        }
    }
}