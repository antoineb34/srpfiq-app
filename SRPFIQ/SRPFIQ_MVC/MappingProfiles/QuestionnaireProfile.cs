using AutoMapper;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Models.Questionnaire;

namespace SRPFIQ_MVC.MappingProfiles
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
