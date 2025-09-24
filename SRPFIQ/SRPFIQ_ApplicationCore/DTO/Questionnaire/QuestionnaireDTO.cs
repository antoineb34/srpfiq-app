using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO.Questionnaire
{
    public class QuestionnaireDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Active { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool PeutEtreSupprime { get; set; } = true;
        public List<QuestionsDTO> Questions { get; set; } = new();

    }
}
