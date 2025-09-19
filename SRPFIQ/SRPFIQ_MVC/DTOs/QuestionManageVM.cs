using Microsoft.AspNetCore.Mvc.Rendering;
using SRPFIQ_MVC.Models.Questionnaire;
using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.DTOs
{
    public class QuestionManageVM
    {
        public int ID { get; set; }
        public int IdQuestionnaire { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Titre { get; set; } = string.Empty;
        public string? TitreCourt { get; set; }
        public string Instructions { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;
        public string? SousType { get; set; }

        public int? DataSourceId { get; set; }
        public List<SelectListItem> DataSources { get; set; } = new();
    }
}
