using System.ComponentModel;

namespace SRPFIQ_ApplicationCore.DTO.Resources
{
    public class ResourceBusinessHoursViewModel
    {
        public int ID { get; set; }

        [Description("Identifiant de la ressources.")]
        public int IdResource { get; set; }

        [Description("La ressource associée.")]
        public ResourcesViewModel Resource { get; set; }

        [Description("Jour de la semaine (0 = dimanche, 6 = samedi).")]
        public int DayOfWeek { get; set; }

        [Description("Heure d’ouverture.")]
        public TimeOnly OpeningTime { get; set; }

        [Description("Heure de fermeture.")]
        public TimeOnly ClosingTime { get; set; }
    }
}
