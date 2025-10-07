using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class QuestionnaireProfile : Profile
    {
        public QuestionnaireProfile()
        {
            CreateMap<Questionnaires, QuestionnaireDTO>();
            CreateMap<QuestionnaireDTO, Questionnaires>();

            //CreateMap<Questionnaires, CreateQuestionnaireDTO>();
            //CreateMap<CreateQuestionnaireDTO, Questionnaires>();

            //CreateMap<Questionnaires, UpdateQuestionnaireDTO>();
            //CreateMap<UpdateQuestionnaireDTO, Questionnaires>();
        }
    }
}
