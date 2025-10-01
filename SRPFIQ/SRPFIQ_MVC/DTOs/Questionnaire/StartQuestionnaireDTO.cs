using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_MVC.DTOs.Questionnaire
{
    public class StartQuestionnaireDTO
    {
        public int IdQuestionnaire { get; set; }
        public int IdRequest { get; set; }
        public int IdUser { get; set; }
    }
}
