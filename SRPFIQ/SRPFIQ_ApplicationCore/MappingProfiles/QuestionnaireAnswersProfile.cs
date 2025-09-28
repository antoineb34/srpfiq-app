using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class QuestionnaireAnswersProfile : Profile
    {
        public QuestionnaireAnswersProfile()
        {
            CreateMap<QuestionnaireAnswers, QuestionnaireAnswersDTO>();
            CreateMap<QuestionnaireAnswersDTO, QuestionnaireAnswers>();
        }
    }
}
