using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.DTO.MaternalExperiencesThemesDTO
{
    public class MaternalExperiencesThemesDTO
    {
        public int ID { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public bool IsPrenatal { get; set; }

        public ICollection<MaternalExperiences> MaternalExperiences { get; set; }
    }
}
