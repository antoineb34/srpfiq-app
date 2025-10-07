using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class QuestionsProfile: Profile
    {
        public QuestionsProfile()
        {
            CreateMap<QuestionnaireQuestions, QuestionsDTO>();
            CreateMap<QuestionsDTO, QuestionnaireQuestions>();
            CreateMap<QuestionnaireQuestions, QuestionsDTO>()
    .ForMember(dest => dest.Type, opt => opt.MapFrom(src => (MainDataType)src.IdMainDataType));

            CreateMap<QuestionsDTO, QuestionnaireQuestions>()
    .ForMember(dest => dest.IdMainDataType,
               opt => opt.MapFrom(src => (int?)src.Type ?? 0));

            CreateMap<QuestionnaireQuestions, QuestionsDTO>()
                .ForMember(dest => dest.Type,
                           opt => opt.MapFrom(src => (MainDataType)src.IdMainDataType));
        }
    }
}
