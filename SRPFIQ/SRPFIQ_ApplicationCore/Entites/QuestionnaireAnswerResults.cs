using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class QuestionnaireAnswerResults
    {
        [Key]
        public int ID { get; set; }
        public int IdQuestionnaireAnswer { get; set; }
        public int IdQuestion { get; set; } 
        public string? Value { get; set; }
        [ForeignKey(nameof(IdQuestionnaireAnswer))]
        public QuestionnaireAnswers QuestionnaireAnswers { get; set; }
        [ForeignKey(nameof(IdQuestion))]
        public QuestionnaireQuestions QuestionnairesQuestions { get; set; }
    }
}
