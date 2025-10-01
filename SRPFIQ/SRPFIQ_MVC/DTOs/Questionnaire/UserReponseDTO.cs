using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_MVC.DTOs.Questionnaire
{
    public class UserReponseDTO
    {
        public int QuestionId { get; set; }
        public string Value { get; set; }
        // Pour gérer multiSelect ou MultiTextField
        public List<string> Values { get; set; } = new List<string>();
    }
}
