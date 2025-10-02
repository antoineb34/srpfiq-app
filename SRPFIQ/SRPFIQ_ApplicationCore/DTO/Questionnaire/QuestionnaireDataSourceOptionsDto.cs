using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO.Questionnaire
{
    public class QuestionnaireDataSourceOptionsDto
    {
        public int ID { get; set; }
        public int IdQuestionnaireDataSource { get; set; }
        public bool Active { get; set; } = true;
        public string DisplayText { get; set; }
    }
}
