using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.DTO.Requests;

namespace SRPFIQ_ApplicationCore.DTO.RequestNote
{
    public class RequestNoteDTO
    {
        public int ID { get; set; }

        public int IdRequest { get; set; }

        public RequestDTO? Request { get; set; }

        public int IdUser { get; set; }

        public UserDTO? User { get; set; }

        public string Note { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime LastModifiedDate { get; set; }
    }
}
