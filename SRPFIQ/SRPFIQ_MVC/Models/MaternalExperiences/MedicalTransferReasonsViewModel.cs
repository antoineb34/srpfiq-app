using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace SRPFIQ_MVC.Models.MaternalExperiences
{
    public class MedicalTransferReasonsViewModel
    {
        [Key]
        public int ID {  get; set; }

        [MaxLength(50)]
        [Description("Référence interne pour le SRPFIQ.")]
        public string Code { get; set; }

        [MaxLength(200)]
        [Description("Nom de la raison médicale.")]
        public string Name { get; set; }
    }
}
