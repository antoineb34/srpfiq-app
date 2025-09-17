using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.QuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.CreateQuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.UpdateQuestionnaireAnswers;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class QuestionnaireAnswersProfile : Profile
    {
        public QuestionnaireAnswersProfile()
        {
            CreateMap<QuestionnaireAnswers, QuestionnaireAnswersDTO>();
            CreateMap<QuestionnaireAnswersDTO, QuestionnaireAnswers>();

            CreateMap<QuestionnaireAnswers, CreateQuestionnaireAnswersDTO>();
            CreateMap<CreateQuestionnaireAnswersDTO, QuestionnaireAnswers>();

            CreateMap<QuestionnaireAnswers, UpdateQuestionnaireAnswersDTO>();
            CreateMap<UpdateQuestionnaireAnswersDTO, QuestionnaireAnswers>();
        }
    }
}
