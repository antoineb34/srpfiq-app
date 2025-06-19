using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class QuestionnaireAnswers
    {
        [Key]
        public int ID { get; set; }
        public int IdQuestionnaire { get; set; }
        public int IdRequest { get; set; } //Foreign key à venir
        public int IdUser { get; set; } //Foreign key à venir
        public int IdStatus  { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }   
        [ForeignKey(nameof(IdQuestionnaire))]
        public Questionnaires Questionnaires { get; set; }
    }
}
