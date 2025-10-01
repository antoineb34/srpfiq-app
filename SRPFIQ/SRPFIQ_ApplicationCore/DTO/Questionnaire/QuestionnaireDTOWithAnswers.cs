using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.DTO.Questionnaire
{
    public class QuestionnaireDTOWithAnswers
    {
        public QuestionnaireDTO Questionnaire { get; set; }
        public QuestionnaireAnswers QuestionnaireAnswer { get; set; }
        public List<UserReponseDTO> Answers { get; set; }
        public RequestDTO Requests { get; set; }
        public string RequestFullName { get; set; }
        public string UserFirstName { get; set; }
        public string UserLastName { get; set; }
        public MeetingsDTO Meetings { get; set; }
    }
}
