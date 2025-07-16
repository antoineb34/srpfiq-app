using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.DTO.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO
{
    public class MedicalNotesDTO
    {
        public int ID {  get; set; }
        public int IdRequest { get; set; }
        public RequestDTO Request { get; set; }
        public int IdUser { get; set; }
        public UserDTO User { get; set; }
        public DateTime EventDate { get; set; }
        public string Description { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
    }
}
