using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO.Questionnaire
{
    public class QuestionnaireQuestionDTO
    {
        public int ID { get; set; }
        public int IdQuestionnaire { get; set; }
        public int Order { get; set; }
        public bool Active { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string ShortTitle { get; set; }
        public string Instructions { get; set; }
        public int IdMainDataType { get; set; }
        public int? IdMainDataSource { get; set; }
        public int? IdSubDataType { get; set; }
        public int? IdSubDataSource { get; set; }
        public List<QuestionnaireDataSourceOptionDTO> Options { get; set; }
    }
}
