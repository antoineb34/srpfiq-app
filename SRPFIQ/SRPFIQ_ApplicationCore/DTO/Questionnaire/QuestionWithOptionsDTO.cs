using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO.Questionnaire
{
    public class QuestionWithOptionsDTO
    {
        public int IdQuestion { get; set; }
        public string Titre { get; set; }
        public string Instructions { get; set; }
        public int? IdMainDataSource { get; set; }
        public List<OptionDTO> Options { get; set; } = new List<OptionDTO>();
        public string ExistingAnswer { get; set; }
    }

    public class OptionDTO
    {
        public int Id { get; set; }
        public string DisplayText { get; set; }
        public string Value { get; set; }
    }

    public class QuestionnaireAnswersSubmissionDTO
    {
        public int QuestionnaireId { get; set; }
        public int RequestId { get; set; }
        public int UserId { get; set; }
        public List<QuestionAnswerDTO> Answers { get; set; } = new List<QuestionAnswerDTO>();
    }

    public class QuestionAnswerDTO
    {
        public int QuestionId { get; set; }
        public string AnswerValue { get; set; }
    }
}
