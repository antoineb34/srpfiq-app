using SRPFIQ_ApplicationCore.Entites;
using System.ComponentModel;

namespace SRPFIQ_MVC.Models.Meeting
{
    public class MeetingsViewModel
    {
        public int ID { get; set; }

        public int IdRequest { get; set; }

        public RequestNote Request { get; set; }

        public int IdUser { get; set; }

        public User User { get; set; }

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
