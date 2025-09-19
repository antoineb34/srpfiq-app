using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.DTO.Questionnaire
{
    public class QuestionnaireDataSourceDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool PeutEtreSupprime { get; set; } = true;
        public List<QuestionnaireDataSourceOptions> Options { get; set; } = new();
    }
}