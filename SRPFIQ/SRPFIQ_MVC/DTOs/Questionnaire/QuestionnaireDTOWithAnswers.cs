using SRPFIQ_MVC.DTOs.Meetings;
using SRPFIQ_MVC.DTOs.Requests;
using SRPFIQ_MVC.Models.Meeting;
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

        // Propriétés pour le portrait statique
        public string MamanRelaisNames { get; set; } // Format: "Julie Smith / Alicia Smith"
        public DateTime? PeriodStart { get; set; } // ReceivedRequestAt
        public DateTime? PeriodEnd { get; set; } // ClosedDate
        public string PeriodStatus { get; set; } // "En cours" si ClosedDate est null
        public StatsMeetingDTO MeetingStats { get; set; }
    }
}
