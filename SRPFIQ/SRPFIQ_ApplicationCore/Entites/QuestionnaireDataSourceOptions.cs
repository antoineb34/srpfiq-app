using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class QuestionnaireDataSourceOptions
    {
        [Key]
        public int ID { get; set; }
        public int IdQuestionnaireDataSource { get; set; }
        public bool Active = true;
        public string DisplayText { get; set; }

        [ForeignKey(nameof(IdQuestionnaireDataSource))]
        public QuestionnaireDataSources QuestionnaireDataSources { get; set; }
    }
}
