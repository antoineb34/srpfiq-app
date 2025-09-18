using Microsoft.AspNetCore.Mvc.Rendering;
using SRPFIQ_MVC.Models.Questionnaire;
using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.DTOs
{
    public class QuestionManageVM
    {
        public int ID { get; set; }
        public int IdQuestionnaire { get; set; }
        [Required]
        public string Title { get; set; }
        public string ShortTitle { get; set; }
        public string Instructions { get; set; }

        [Required]
        public MainDataType IdMainDataType { get; set; }
        public MainDataType? IdSubDataType { get; set; }

        public int? IdMainDataSource { get; set; }
        public int? IdSubDataSource { get; set; }

        public bool Active { get; set; }

        public List<SelectListItem> MainDataTypes { get; set; }
        public List<SelectListItem> SubDataTypes { get; set; }
        public List<SelectListItem> MainDataSources { get; set; }
        public List<SelectListItem> SubDataSources { get; set; }
    }
}
