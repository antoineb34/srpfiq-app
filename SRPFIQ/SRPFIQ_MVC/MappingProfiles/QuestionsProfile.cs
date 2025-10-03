using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.MappingProfiles
{
    public class QuestionsProfile: Profile
    {
        public QuestionsProfile()
        {
            CreateMap<QuestionnaireQuestions, QuestionsDTO>();
            CreateMap<QuestionsDTO, QuestionnaireQuestions>();
            CreateMap<QuestionnaireQuestions, QuestionsDTO>()
    .ForMember(dest => dest.Type, opt => opt.MapFrom(src => (MainDataType)src.IdMainDataType));

        }
    }
}
