using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SRPFIQ_ApplicationCore.DTO.Users;

namespace SRPFIQ_ApplicationCore.DTO.CreateRequestNote
{
    public class CreateRequestNoteDTO
    {
        public int IdRequest { get; set; }

        public int IdUser { get; set; }

        [Required]
        public string Note { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
    }
}
