using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO.Questionnaire
{
    public class UserReponseDTO
    {
        public int ID { get; set; }
        public int QuestionId { get; set; }
        public string? Value { get; set; }
        // Pour gérer multiSelect ou MultiTextField
        public List<AnswerValueDTO> Values { get; set; } = new List<AnswerValueDTO>();
        // Pour gérer CompositeTable
        public List<CompositeAnswerDTO>? CompositeValues { get; set; } = new();
    }
    public class AnswerValueDTO
    {
        public int Id { get; set; }
        public string Value { get; set; }
    }

    public class CompositeAnswerDTO
    {
        public int Id { get; set; }
        public string Value { get; set; } // ex: "Isolement"
        public bool Nomme { get; set; }
        public bool Comble { get; set; }
    }
}