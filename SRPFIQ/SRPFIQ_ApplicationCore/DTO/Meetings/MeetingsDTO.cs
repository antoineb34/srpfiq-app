using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO
{
    public class MeetingsDTO
    {
        public int ID { get; set; }

        public int IdRequest { get; set; }

        public int IdUser { get; set; }

        public int MeetingNumber { get; set; }

        public DateTime EventDate { get; set; }
               
        public int IdMeetingType { get; set; }
               
        public int Amount { get; set; }

        public string? Note { get; set; }

        public string? Action { get; set; }

        public string? Delay { get; set; }
               
        public DateTime CreatedDate { get; set; }
               
        public DateTime LastModifiedDate { get; set; }
    }
}
