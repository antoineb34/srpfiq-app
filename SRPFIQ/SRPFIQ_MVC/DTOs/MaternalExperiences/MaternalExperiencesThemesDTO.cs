
using SRPFIQ_MVC.Models.MaternalExperiences;

namespace SRPFIQ_MVC.DTOs.MaternalExperiencesThemesDTO
{
    public class MaternalExperiencesThemesDTO
    {
        public int ID { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public bool IsPrenatal { get; set; }

        public ICollection<MaternalExperiencesViewModel> MaternalExperiences { get; set; }
    }
}
