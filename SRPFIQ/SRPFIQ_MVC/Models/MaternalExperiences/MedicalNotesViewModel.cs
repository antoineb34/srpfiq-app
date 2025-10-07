using SRPFIQ_MVC.Models;
using SRPFIQ_MVC.Models.Request;
using SRPFIQ_MVC.Models.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_MVC.Models.MaternalExperiences
{
    public class MedicalNotesViewModel
    {
        [Key]
        public int ID {  get; set; }

        [Description("Identifiant de la demande")]
        public int IdRequest { get; set; }
        [ForeignKey(nameof(IdRequest))]
        public RequestViewModel? Request { get; set; }

        [Description("Identifiant de l’utilisateur ayant créé la note médicale.")]
        public int IdUser { get; set; }
        [ForeignKey(nameof(IdUser))]
        public UserViewModel? User { get; set; }

        [Description("Date et heure de l’événement ")]
        public DateTime EventDate { get; set; }

        [Description("Description de l’intervention médical ")]
        [DisplayName("Intervention")]
        public string Description { get; set; }
        
        [Description("Champ texte libre ")]
        public string? Notes { get; set; }

        [Description("Date de création système ")]
        public DateTime CreatedDate { get; set; }
        
        [Description("Date de dernière modification")]
        public DateTime LastModifiedDate { get; set; }

        private string _eventDateOnly;
        private string _eventTimeOnly;

        [NotMapped]
        public string EventDateOnly
        {
            get => string.IsNullOrEmpty(_eventDateOnly) ? EventDate.ToString("yyyy-MM-dd") : _eventDateOnly;
            set => _eventDateOnly = value;
        }

        [NotMapped]
        public string EventTimeOnly
        {
            get => string.IsNullOrEmpty(_eventTimeOnly) ? EventDate.ToString("HH:mm") : _eventTimeOnly;
            set => _eventTimeOnly = value;
        }
    }
}
