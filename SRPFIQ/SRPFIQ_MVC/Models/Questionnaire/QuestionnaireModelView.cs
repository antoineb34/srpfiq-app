using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.Models.Questionnaire
{
    public class QuestionnaireModelView
    {
        public int IdRequest { get; set; }
        public int IdUser { get; set; }
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }

        public List<QuestionnaireQuestions> Questions { get; set; }

        public Dictionary<int, string> Answers { get; set; } = new Dictionary<int, string>();

        // Pour les besoins et thèmes abordés
        public List<string> BesoinsNommes { get; set; }
        public List<string> BesoinsCombles { get; set; }
        public List<string> BesoinsHorsMandat { get; set; }
        public List<string> ThemesAbordes { get; set; }
    }
}
