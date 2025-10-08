using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using SRPFIQ_MVC.Models.Questionnaire;
using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.DTOs
{
    public class QuestionManageVM
    {
        public int ID { get; set; }
        public int IdQuestionnaire { get; set; }
        public bool Active { get; set; }
        public string Nom { get; set; }
        public string Titre { get; set; }
        public string TitreCourt { get; set; }
        public string Instructions { get; set; }
        public string Type { get; set; }
        public string SousType { get; set; }
        public int? SousDataSourceId { get; set; }
        public int? DataSourceId { get; set; }
        [ValidateNever]
        public List<SelectListItem> DataSources { get; set; }

        public int IdMainDataType { get; set; }
        public int? IdSubDataType { get; set; }
    }
}
