using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO.Questionnaire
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

    }
}
