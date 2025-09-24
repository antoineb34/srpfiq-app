using SRPFIQ_ApplicationCore.DTO.Questionnaire;

namespace SRPFIQ_MVC.DTOs
{
    public class QuestionnaireVM
    {
        public int QuestionnaireId { get; set; }
        public int RequestId { get; set; }
        public int UserId { get; set; }

        // Liste des questions avec leurs options
        public List<QuestionWithOptionsDTO> Questions { get; set; } = new();

        // Pour gérer la navigation (page courante, total pages, etc.)
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }

        // Pour stocker les réponses temporaires de l’utilisateur
        public Dictionary<int, string> Answers { get; set; } = new();
    }
}
