using System.ComponentModel;
using System.Text.Json.Serialization;

namespace SRPFIQ_ApplicationCore.DTO.CreateResourceCities
{
    public class CreateResourceCitiesDTO
    {
        [Description("Nom du quartier.")]
        public string Name { get; set; }

        [Description("Si le quartier est disponible ou non.")]
        public bool Active { get; set; } = true;

        [Description("Date de la création système du quartier.")]
        public DateTime CreatedDate { get; set; }
    }
}
