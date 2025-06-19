using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class QuestionnaireQuestions
    {
        [Key]
        public int ID { get; set; }
        public int IdQuestionnaire { get; set; }
        public int Order { get; set; }
        public bool Active = true;
        public string Name { get; set; }
        public string Title { get; set; }
        public string? ShortTitle { get; set; }
        public string Instructions { get; set; }
        public int IdMainDataType { get; set; }
        public int? IdMainDataSource { get; set; } //Foreign key à venir
        public int? IdSubDataType { get; set; }
        public int? IdSubDataSource { get; set; } //Foreign key à venir

        [ForeignKey(nameof(IdQuestionnaire))]
        public Questionnaires Questionnaires { get; set; }
    }
}
