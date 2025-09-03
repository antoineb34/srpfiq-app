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
    public class MaternalExperiences
    {
        [Key]
        public int ID {  get; set; }

        [Description("Identifiant de la demande.")]
        public int IdRequest { get; set; }

        [ForeignKey(nameof(IdRequest))]
        public Request? Request { get; set; }

        [Description("Date réelle d’accouchement.")]
        public DateTime? BirthDate { get; set; }

        [Description("Grosseur à la naissance (jours).")]
        public int? SizeAtBirthDays { get; set; }

        [Description("Grosseur à la naissance (sem).")]
        public int? SizeAtBirthWeeks { get; set; }

        [MaxLength(100)]
        [Description("Nom du bébé.")]
        public string? BabyName { get; set; }

        [MaxLength(1)]
        [Description("Sexe du bébé.")]
        public string? BabyGender  { get; set; }

        [Description("Identifiant du lieu d’accouchement.")]
        public int? IdBirthPlace { get; set; }
        
        [ForeignKey(nameof(IdBirthPlace))]
        public BirthPlaces? BirthPlaces { get; set; }
        
        [MaxLength(100)]
        [Description("Si Autre comme option pour le lieu d’accouchement.")]
        public string? BirthPlaceOther { get; set; }

        [Description("Accouchement naturel?")]
        public bool IsNaturalDelivery { get; set; } = false;

        [Description("Déclenchement?")]
        public bool HadInductionLabor { get; set; } = false;

        [Description("Méthodes naturelles de soulagement?")]
        public bool HadNaturalReliefs { get; set; } = false;

        [Description("Soutien psychologique?")]
        public bool HadPsychologicalSupport { get; set; } = false;

        [Description("Rupture des membranes?")]
        public bool HadMembranesRupture { get; set; } = false;

        [Description("Péridurale?")]
        public bool HadEpidural { get; set; } = false;

        [Description("Autre anesthésiant?")]
        public bool HadOtherAnesthetic { get; set; } = false;

        [Description("Épisiotomie ? ")]
        public bool HadEpisiotomy { get; set; } = false;

        [Description("Ventouse et/ou forcep?")]
        public bool HadSuctionCupsForceps { get; set; } = false;

        [Description("Césarienne planifiée?")]
        public bool HadPlannedCesarean { get; set; } = false;

        [Description("Césarienne non planifiée?")]
        public bool HadUnplannedCesarean { get; set; } = false;

        [Description("Décès?")]
        public bool HadDeceased { get; set; } = false;

        [Description("Transfert?")]
        public bool HasBeenTransfered { get; set; } = false;

        [Description("Identifiant de la raison du transfert.")]
        public int? IdMedicalTransferReason { get; set; }

        [ForeignKey(nameof(IdMedicalTransferReason))]
        public MedicalTransferReasons? MedicalTransferReasons { get; set; }

        [Description("Allaitement à la naissance?")]
        public bool IsBreastFeedingAtBirth { get; set; } = false;

        [Description("Allaitement à six semaines")]
        public bool IsBreastFeedingSixWeeks { get; set; } = false;

        [MaxLength(200)]
        [Description("Raisons si non.")]
        public string? BreastFeedingNotes { get; set; }

        [Description("Date de création système.")]
        public DateTime CreatedDate { get; set; }

        [Description("Date de dernière modification système.")]
        public DateTime LastModifiedDate { get; set; }

        [Description("Liste des thèmes d'expériences maternelles.")]
        public ICollection<MaternalExperiences_MaternalExperiencesThemes> MaternalExperiences_MaternalExperiencesThemes { get; set; }

    }
}
