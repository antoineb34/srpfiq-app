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
        public string? BabyName { get; set; }

        [DisplayName("Sexe du bébé")]
        public string? BabyGender { get; set; }

        [DisplayName("Lieu d'accouchement")]
        public int? IdBirthPlace { get; set; }
        public BirthPlacesViewModel? BirthPlaces { get; set; }

        [DisplayName("Précisez")]
        public string? BirthPlaceOther { get; set; }

        [DisplayName("Accouchement naturel")]
        public bool IsNaturalDelivery { get; set; } = false;

        [DisplayName("Déclenchement")]
        public bool HadInductionLabor { get; set; } = false;

        [DisplayName("Méthodes naturelles de soulagement")]
        public bool HadNaturalReliefs { get; set; } = false;

        [DisplayName("Soutien psychologique")]
        public bool HadPsychologicalSupport { get; set; } = false;

        [DisplayName("Rupture des membranes")]
        public bool HadMembranesRupture { get; set; } = false;

        [DisplayName("Péridurale")]
        public bool HadEpidural { get; set; } = false;

        [DisplayName("Autre anesthésiant")]
        public bool HadOtherAnesthetic { get; set; } = false;

        [DisplayName("Épisiotomie")]
        public bool HadEpisiotomy { get; set; } = false;

        [DisplayName("Ventouse et/ou Forceps")]
        public bool HadSuctionCupsForceps { get; set; } = false;

        [DisplayName("Césarienne prévue")]
        public bool HadPlannedCesarean { get; set; } = false;

        [DisplayName("Césarienne non prévue")]
        public bool HadUnplannedCesarean { get; set; } = false;

        [DisplayName("Décès")]
        public bool HadDeceased { get; set; } = false;

        [DisplayName("Transfert")]
        public bool HasBeenTransfered { get; set; } = false;

        [DisplayName("Raison du transfert médical")]
        public int? IdMedicalTransferReason { get; set; }
        public MedicalTransferReasonsViewModel? MedicalTransferReasons { get; set; }

        [DisplayName("Allaitement à la naissance")]
        public bool IsBreastFeedingAtBirth { get; set; } = false;

        [DisplayName("Allaitement à six semaines")]
        public bool IsBreastFeedingSixWeeks { get; set; } = false;

        [DisplayName("Précisez")]
        public string? BreastFeedingNotes { get; set; }

        [DisplayName("Créé le")]
        public DateTime CreatedDate { get; set; }

        [DisplayName("Modifié le")]
        public DateTime LastModifiedDate { get; set; }

        public ICollection<MaternalExperiencesThemesViewModel>? MaternalExperiencesThemes { get; set; }
        public List<int>? SelectedPreNatalThemeIDs { get; set; }
        public List<int>? SelectedPostNatalThemeIDs { get; set; }
    }
}
