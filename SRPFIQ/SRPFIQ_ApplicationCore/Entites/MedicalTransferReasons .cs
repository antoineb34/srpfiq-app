using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class MedicalTransferReasons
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
