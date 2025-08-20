using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_MVC.Models.Questionnaire
{
    public class QuestionnaireDataSourceOptions
    {
        [Key]
        [Description("Identifiant du questionnaire Data source options.")]
        public int ID { get; set; }
        [Description("Identifiant du questionnaire Data source.")]
        public int IdQuestionnaireDataSource { get; set; }
        [Description("Si inactif, ne sera pas affichée dans le contrôle HTML. .")]
        public bool Active { get; set; } = true;
        [MaxLength(100)]
        [Description("Libellée qui est affiché conjointement avec le contrôle HTML.")]
        public string DisplayText { get; set; }

        [ForeignKey(nameof(IdQuestionnaireDataSource))]
        public QuestionnaireDataSources QuestionnaireDataSources { get; set; }
    }
}
