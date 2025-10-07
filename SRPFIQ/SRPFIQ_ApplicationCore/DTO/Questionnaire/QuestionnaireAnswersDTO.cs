using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO.Questionnaire
{
    public class QuestionnaireAnswersDTO
    {
        
        public int ID { get; set; }
        public int IdQuestionnaire { get; set; }
        public int IdRequest { get; set; } 
        public int IdUser { get; set; } 
        public int IdStatus  { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }

        public Questionnaires Questionnaires { get; set; }

        public Request? Requests { get; set; }

        public User Users { get; set; }

        // Collection des réponses
        public List<UserReponseDTO> Responses { get; set; } = new List<UserReponseDTO>();
    }
}
