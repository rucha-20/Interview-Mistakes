using AutoMapper;
using InterviewMistakes.DTOs;
using InterviewMistakes.Models;
using System.Runtime;

namespace InterviewMistakes.Mappings
{
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<interview_mistake, InterviewMistakeDTO>().ForMember(d => d.mistakeTypeDto,
                o => o.MapFrom(s => s.mistake_type))
                .ForMember(d => d.difficultyLevelDTO,
                o => o.MapFrom(s => s.difficulty_level)).ReverseMap();
            CreateMap<interview_mistake, CreateInterviewMistakeDTO>().ReverseMap();
            CreateMap<mistake_type, MistakeTypeDTO>().ReverseMap();
            CreateMap<mistake_type, CreateMistakeTypeDTO>().ReverseMap(); 
            CreateMap<difficulty_level, DifficultyLevelDTO>().ReverseMap();

        }
    }
}
