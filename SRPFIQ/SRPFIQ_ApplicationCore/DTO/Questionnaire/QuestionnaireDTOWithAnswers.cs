using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SRPFIQ_ApplicationCore.DTO.Meetings;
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

        // Propriétés pour le portrait statique
        public string MamanRelaisNames { get; set; } // Format: "Julie Smith / Alicia Smith"
        public DateTime? PeriodStart { get; set; } // ReceivedRequestAt
        public DateTime? PeriodEnd { get; set; } // ClosedDate
        public StatsMeetingDTO MeetingStats { get; set; } 
    }
}
