using AutoMapper;
using BLL.DTOs;
using DAL.Entities;

namespace BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDTO>().ReverseMap();
            CreateMap<Auditorium, AuditoriumDTO>().ReverseMap();
            CreateMap<Group, GroupDTO>().ReverseMap();
            CreateMap<Discipline, DisciplineDTO>().ReverseMap();
            CreateMap<StudentGroup, StudentGroupDTO>().ReverseMap();
            CreateMap<Teacher, TeacherDTO>().ReverseMap();

            // 1. Мапінг з Бази Даних на Фронтенд (збираємо всі назви для відображення)
            CreateMap<ScheduleItem, ScheduleItemDTO>()
                .ForMember(dest => dest.TeacherName, 
                           opt => opt.MapFrom(src => src.Teacher.LastName + " " + src.Teacher.FirstName))
                .ForMember(dest => dest.DisciplineName, 
                           opt => opt.MapFrom(src => src.Discipline.Name))
                .ForMember(dest => dest.GroupName, 
                           opt => opt.MapFrom(src => src.Group.Name))
                .ForMember(dest => dest.AuditoriumName, 
                           opt => opt.MapFrom(src => src.Auditorium.Name));

            // 2. Мапінг з Фронтенду в Базу Даних (ІГНОРУЄМО об'єкти, щоб БД не робила дублікатів!)
            CreateMap<ScheduleItemDTO, ScheduleItem>()
                .ForMember(dest => dest.Teacher, opt => opt.Ignore())
                .ForMember(dest => dest.Discipline, opt => opt.Ignore())
                .ForMember(dest => dest.Group, opt => opt.Ignore())
                .ForMember(dest => dest.Auditorium, opt => opt.Ignore());
        }
    }
}