using SRPFIQ_MVC.DTOs.Meetings;
using SRPFIQ_MVC.DTOs.Requests;
using SRPFIQ_MVC.Models.Questionnaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_MVC.DTOs.Questionnaire
{
    public class QuestionnaireDTOWithAnswers
    {
        public QuestionnaireDTO Questionnaire { get; set; }
        public QuestionnaireAnswersViewModel QuestionnaireAnswer { get; set; }
        public List<UserReponseDTO> Answers { get; set; }
        public RequestDTO Requests { get; set; }
        public string RequestFullName { get; set; }
        public string UserFirstName { get; set; }
        public string UserLastName { get; set; }
        public MeetingsDTO Meetings { get; set; }
    }
}
