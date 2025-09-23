using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRPFIQ_MVC.Models.Questionnaire
{
    public class QuestionnaireAnswersViewModel
    {
        [Key]
        [Description("Identifiant de la réponse.")]
        public int ID { get; set; }
        [Description("Identifiant du questionnaire ayant été utilisé. .")]
        public int IdQuestionnaire { get; set; }
        [Description("Identifiant de la demande pour laquelle le questionnaire est rempli.")]
        public int IdRequest { get; set; } 
        [Description("Identifiant du bénévole qui a rempli le questionnaire.")]
        public int IdUser { get; set; } 
        [Description("Statut de la réponse.")]
        public int IdStatus  { get; set; }
        [Description("Date de création système.")]
        public DateTime CreatedDate { get; set; }
        [Description("Date de dernière modification.")]
        public DateTime LastModifiedDate { get; set; }

        [ForeignKey(nameof(IdQuestionnaire))]
        public QuestionnaireDTO Questionnaires { get; set; }

        [ForeignKey(nameof(IdRequest))]
        public object Requests { get; set; } = null!; // Placeholder until Request model is ready

        [ForeignKey(nameof(IdUser))]
        public object Users { get; set; } = null!; // Placeholder until User model is ready
    }
}
