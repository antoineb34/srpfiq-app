using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class Questionnaires
    {
        [Key]
        public int ID {  get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Active = false;
        public DateTime CreatedDate { get; set; }
    }
}
