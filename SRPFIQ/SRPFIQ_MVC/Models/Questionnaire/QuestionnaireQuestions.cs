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
    public class QuestionnaireQuestions
    {
        [Key]
        [Description("Identifiant de question.")]
        public int ID { get; set; }
        [Description("Identifiant du questionnaire.")]
        public int IdQuestionnaire { get; set; }
        [Description("Ordre de présentation dans le questionnaire.")]
        public int Order { get; set; }
        [Description("Détermine si une question est active.")]
        public bool Active { get; set; } = true;
        [MaxLength(100)]
        [Description("Terme non unique permettant à l’utilisateur de distinguer une question d’une autre.")]
        public string Name { get; set; }
        [MaxLength(100)]
        [Description("Entête décrivant la question.")]
        public string Title { get; set; }
        [MaxLength(50)]
        [Description("Entête plus court décrivant la question. On l’utilise dans la section de rapport.")]
        public string? ShortTitle { get; set; }
        [MaxLength(500)]
        [Description("Description en lien avec la question permettant d’offrir des détails à l’utilisateur.")]
        public string Instructions { get; set; }
        [Description("Type de contrôle HTML.")]
        public int IdMainDataType { get; set; }
        [Description("Foreign Key de la table QuestionnaireDataSources.")]
        public int? IdMainDataSource { get; set; }
        [Description("Si IdMainDataType est 6, il faut préciser un deuxième type de contrôle HTML...")]
        public int? IdSubDataType { get; set; }
        [Description("La source de données pour le champ IdSubDataType.")]
        public int? IdSubDataSource { get; set; }

        public List<QuestionnaireDataSourceOptions> Options { get; set; }
        [ForeignKey(nameof(IdQuestionnaire))]
        public Questionnaires Questionnaires { get; set; }
        [ForeignKey(nameof(IdMainDataSource))]
        public QuestionnaireDataSources QuestionnairesDataSources { get; set; }
    }
    public enum MainDataType
    {
        [Description("Champ texte")]
        TextField = 1,

        [Description("Radio Bouton")]
        RadioButton = 2,

        [Description("Case à cocher")]
        CheckBox = 3,

        [Description("Liste déroulante")]
        DropdownList = 4,

        [Description("Liste déroulante multiple")]
        MultiSelectList = 5,

        [Description("Tableau composé")]
        CompositeTable = 6,

        [Description("Champ texte multiple de type Int")]
        MultiTextFieldInt = 7
    }
}
