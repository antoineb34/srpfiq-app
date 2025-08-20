using SRPFIQ_ApplicationCore.Entites;
<<<<<<<< HEAD:SRPFIQ/SRPFIQ_ApplicationCore/DTO/Meeting/MeetingsDTO.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.DTO.Requests;

namespace SRPFIQ_ApplicationCore.DTO.Meeting
========

namespace SRPFIQ_ApplicationCore.DTO.Meetings
>>>>>>>> dev:SRPFIQ/SRPFIQ_ApplicationCore/DTO/Meetings/MeetingsDTO.cs
{
    public class MeetingsDTO
    {
        public int ID { get; set; }

        public int IdRequest { get; set; }

        public RequestDTO Request { get; set; }

        public int IdUser { get; set; }

        public UserDTO User { get; set; }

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
