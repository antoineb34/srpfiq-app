using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRPFIQ_ApplicationCore.Entites
{
    [Description("Table qui permet de définir les heures d’ouverture et de fermeture d’une ressource." +
        " L’absence d’une entrée pour un jour de la semaine implique que celle-ci est fermée pour ce jour.")]
    public class ResourceBusinessHours
    {
        [Key]
        public int ID { get; set; }

        [Description("Identifiant de la ressources.")]
        public int IdResource { get; set; }

        [Description("La ressource associée.")]
        [ForeignKey(nameof(IdResource))]
        public Resources Resource { get; set; }

        [Description("Jour de la semaine (0 = dimanche, 6 = samedi).")]
        public int DayOfWeek { get; set; }

        [Description("Heure d’ouverture.")]
        public TimeOnly OpeningTime { get; set; }

        [Description("Heure de fermeture.")]
        public TimeOnly ClosingTime { get; set; }
    }
}
