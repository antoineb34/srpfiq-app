using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO.MedicalTransferReasonsDTO
{
    public class MedicalTransferReasonsDTO
    {
        public int ID {  get; set; }

        public string Code { get; set; }

        public string Name { get; set; }
    }
}
