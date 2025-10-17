using SRPFIQ_MVC.Models.Questionnaire;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_MVC.DTOs.Questionnaire
{
    public class QuestionsDTO
    {
        public int ID { get; set; }
        public int IdQuestionnaire { get; set; }
        public int Order { get; set; }
        public bool Active { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string? ShortTitle { get; set; }
        public string Instructions { get; set; }
        public MainDataType? Type { get; set; }
        public string TypeName => Type?.ToString() ?? string.Empty;
        public MainDataType? IdMainDataType { get; set; }  
        public int? IdMainDataSource { get; set; } 
        public MainDataType? IdSubDataType { get; set; }
        public int? IdSubDataSource { get; set; }

        // Pour contrôler si on peut supprimer
        public bool PeutEtreSupprime { get; set; }
        public List<QuestionnaireDataSourceOptions> Options { get; set; } = new();

        // Récupère la description de l'énumération
        public string TypeDescription =>
            Type.HasValue ? GetEnumDescription(Type.Value) : string.Empty;

        private static string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = (DescriptionAttribute?)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
            return attribute?.Description ?? value.ToString();
        }
    }
}
