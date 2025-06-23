using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class MedicalNotes
    {
        [Key]
        public int ID {  get; set; }

        [Description("Identifiant de la demande")]
        public int IdRequest { get; set; }
        [ForeignKey(nameof(IdRequest))]
        public Request Request { get; set; }

        [Description("Identifiant de l’utilisateur ayant créé la note médicale.")]
        public int IdUser { get; set; }
        [ForeignKey(nameof(IdUser))]
        public User User { get; set; }

        [Description("Date et heure de l’événement ")]
        public DateTime EventDate { get; set; }

        [Description("Description de l’intervention médical ")]
        public string Description { get; set; }
        
        [Description("Champ texte libre ")]
        public string? Notes { get; set; }

        [Description("Date de création système ")]
        public DateTime CreatedDate { get; set; }
        
        [Description("Date de dernière modification")]
        public DateTime LastModifiedDate { get; set; }
    }
}
