using AutoMapper;
using Entities.DataTransferObjects;
using Entities.Models;

namespace WebApi.AutoMapper 
{ 
    public class MapperProfile : Profile 
    {
        public MapperProfile()
        {
            CreateMap<Department, DepartmentDtoForUpdate>().ReverseMap();
            CreateMap<Department, DepartmentDtoForCreate>().ReverseMap();

            CreateMap<Department, DepartmentDto>()
                .ForMember(dest => dest.CreatedAt,
                opt => opt.MapFrom(src => src.CreatedAt.ToString("yyyy-MM-dd")));

            CreateMap<Job, JobDtoForUpdate>().ReverseMap();
            CreateMap<Job, JobDtoForCreate>().ReverseMap();

            CreateMap<Job, JobDto>()
                .ForMember(dest => dest.CreatedAt,
                opt => opt.MapFrom(src => src.CreatedAt.ToString("yyyy-MM-dd")));

            CreateMap<Employee, EmployeeDto>().ReverseMap();
            CreateMap<Employee, EmployeeDtoForUpdate>().ReverseMap();
            CreateMap<Employee, EmployeeDtoForCreate>().ReverseMap();

            CreateMap<UserForRegistrationDto, AppUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName)) 
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))       
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.RegisterDate, opt => opt.MapFrom(src => DateTime.Now));
        }
    }
}