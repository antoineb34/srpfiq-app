using SRPFIQ_ApplicationCore.DTO.QuestionnaireAnswers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        [Description("Identifiant du résultat de la réponse.")]
        public int ID { get; set; }
        [Description("Identifiant de la réponse.")]
        public int IdQuestionnaireAnswer { get; set; }
        [Description("Référence à la question qui a été répondu.")]
        public int IdQuestion { get; set; }
        [Description("Réponse de l’utilisateur pour la question.")]
        public string? Value { get; set; }

        [ForeignKey(nameof(IdQuestionnaireAnswer))]
        public QuestionnaireAnswersDTO QuestionnaireAnswers { get; set; }
        [ForeignKey(nameof(IdQuestion))]
        public QuestionnaireQuestions QuestionnairesQuestions { get; set; }
    }
}
