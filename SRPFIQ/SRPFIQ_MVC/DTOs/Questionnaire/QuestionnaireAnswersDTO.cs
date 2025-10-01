using SRPFIQ_MVC.Models.Questionnaire;
using SRPFIQ_MVC.Models.Request;
using SRPFIQ_MVC.Models.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_MVC.DTOs.Questionnaire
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

        public RequestViewModel Requests { get; set; }

        public UserViewModel Users { get; set; }

        // Collection des réponses
        public List<UserReponseDTO> Responses { get; set; } = new List<UserReponseDTO>();
    }
}
