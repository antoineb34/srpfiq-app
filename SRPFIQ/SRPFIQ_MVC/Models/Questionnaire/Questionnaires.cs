using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace SRPFIQ_MVC.Models.Questionnaire
{
    public class Questionnaires
    {
        [Key]
        [Description("Identifiant du questionnaire.")]
        public int ID {  get; set; }
        [MaxLength(100)]
        [Description("Terme non unique permettant à l’utilisateur de distinguer un questionnaire d’un autre.")]
        public string Name { get; set; } 
        [MaxLength(500)]
        [Description("Description du questionnaire.")]
        public string? Description { get; set; }
        [Description("Détermine si une question est active.")]
        public bool Active { get; set; } = false;
        [Description("Date de création système.")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public List<QuestionsDTO> Questions { get; internal set; }
    }
}
