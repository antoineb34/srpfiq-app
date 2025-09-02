using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class Meetings
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int IdRequest { get; set; }

        [ForeignKey(nameof(IdRequest))]
        public Request Request { get; set; }

        [Required]
        public int IdUser { get; set; }

        [ForeignKey("IdUser")]
        public User User { get; set; }

        [Required]
        public int MeetingNumber { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public int IdMeetingType { get; set; }

        [Required]
        public int Amount { get; set; }

        public string? Note { get; set; }

        public string? Action { get; set; }

        public string? Delay { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public DateTime LastModifiedDate { get; set; }
    }
}
