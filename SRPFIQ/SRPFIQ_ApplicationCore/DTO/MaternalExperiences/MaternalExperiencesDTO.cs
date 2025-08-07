using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SRPFIQ_ApplicationCore.Entites;
namespace SRPFIQ_ApplicationCore.DTO.MaternalExperiencesDTO
{
    public class MaternalExperiencesDTO
    {
        public int ID { get; set; }
        public int IdRequest { get; set; }
        public Request Request { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? SizeAtBirthDays { get; set; }
        public int? SizeAtBirthWeeks { get; set; }
        public string BabyName { get; set; }
        public string BabyGender { get; set; }
        public int? IdBirthPlace { get; set; }
        public BirthPlaces? BirthPlaces { get; set; }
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
        public int? IdMedicalTransferReason { get; set; }
        public MedicalTransferReasons? MedicalTransferReasons { get; set; }
        public bool IsBreastFeedingAtBirth { get; set; } = false;
        public bool IsBreastFeedingSixWeeks { get; set; } = false;
        public string? BreastFeedingNotes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public ICollection<MaternalExperiencesThemes>? MaternalExperiencesThemes { get; set; }
    }
}
