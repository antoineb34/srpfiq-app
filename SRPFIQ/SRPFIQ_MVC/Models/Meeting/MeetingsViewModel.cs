using SRPFIQ_ApplicationCore.Entites;
using System.ComponentModel;

namespace SRPFIQ_MVC.Models.Meeting
{
    public class MeetingsViewModel
    {
        public int ID { get; set; }

        public int IdRequest { get; set; }

        public RequestNote? Request { get; set; }

        public int IdUser { get; set; }

        public User? User { get; set; }

        [DisplayName("Numéro du meeting")]
        public int MeetingNumber { get; set; }

        [DisplayName("Date de la rencontre")]
        public DateTime EventDate { get; set; }

        [DisplayName("Type de rencontre")]
        public int IdMeetingType { get; set; }

        [DisplayName("Durée (min) / Nombre (texto)")]
        public int Amount { get; set; }

        public string? Note { get; set; }

        public string? Action { get; set; }

        [DisplayName("Délais")]
        public string? Delay { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime LastModifiedDate { get; set; }
    }
}
