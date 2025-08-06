using SRPFIQ_MVC.Models.Request;
using System.ComponentModel;

namespace SRPFIQ_MVC.Models.MaternalExperiences
{
    public class MaternalExperiencesViewModel
    {
        public int ID { get; set; }
        public int IdRequest { get; set; }
        public RequestViewModel? Request { get; set; }

        [DisplayName("Date d'accouchement")]
        public DateTime? BirthDate { get; set; }

        [DisplayName("Gx à la naissance (Jours)")]
        public int? SizeAtBirthDays { get; set; }

        [DisplayName("Gx à la naissance (Sem)")]
        public int? SizeAtBirthWeeks { get; set; }

        [DisplayName("Nom du bébé")]
        public string BabyName { get; set; }

        [DisplayName("Sexe du bébé")]
        public string BabyGender { get; set; }

        [DisplayName("Lieu d'accouchement")]
        public int? IdBirthPlace { get; set; }
        public BirthPlacesViewModel? BirthPlaces { get; set; }
        public string? BirthPlaceOther { get; set; }
        public bool IsNaturalDelivery { get; set; } = false;
        public bool HadInductionLabor { get; set; } = false;
        public bool HadNaturalReliefs { get; set; } = false;
        public bool HadPsychologicalSupport { get; set; } = false;
        public bool HadMembranesRupture { get; set; } = false;
        public bool HadEpidural { get; set; } = false;
        public bool HadOtherAnesthetic { get; set; } = false;
        public bool HadEpisiotomy { get; set; } = false;
        public bool HadSuctionCupsForceps { get; set; } = false;
        public bool HadPlannedCesarean { get; set; } = false;
        public bool HadUnplannedCesarean { get; set; } = false;
        public bool HadDeceased { get; set; } = false;
        public bool HasBeenTransfered { get; set; } = false;
        [DisplayName("Raison du transfert médical")]
        public int? IdMedicalTransferReason { get; set; }
        public MedicalTransferReasonsViewModel? MedicalTransferReasons { get; set; }
        public bool IsBreastFeedingAtBirth { get; set; } = false;
        public bool IsBreastFeedingSixWeeks { get; set; } = false;
        public string? BreastFeedingNotes { get; set; }
        [DisplayName("Créé le")]
        public DateTime CreatedDate { get; set; }
        [DisplayName("Modifié le")]
        public DateTime LastModifiedDate { get; set; }
        public ICollection<MaternalExperiencesThemesViewModel>? MaternalExperiencesThemes { get; set; }
    }
}
