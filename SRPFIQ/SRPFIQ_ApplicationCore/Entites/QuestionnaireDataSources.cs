using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class QuestionnaireDataSources
    {
        [Key]
        [Description("Identifiant du questionnaire Data source.")]
        public int ID { get; set; }
        [MaxLength(100)]
        [Description("Terme non unique permettant à l’utilisateur de distinguer une source de données d’une autre.")]
        public string Name { get; set; }
        [Description("Détermine si une question est active.")]
        public bool Active { get; set; } = true;
        [Description("Date de création système.")]
        public DateTime CreatedDate { get; set; }
        public List<QuestionnaireDataSourceOptions> Options { get; set; } = new();

    }
}
