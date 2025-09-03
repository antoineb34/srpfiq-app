using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesThemesDTO;
using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SRPFIQ_ApplicationCore.DTO.CreateMaternalExperiencesDTO
{
    public class CreateMaternalExperiencesDTO
    {
        public int IdRequest { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? SizeAtBirthDays { get; set; }
        public int? SizeAtBirthWeeks { get; set; }
        public string? BabyName { get; set; }
        public string? BabyGender { get; set; }
        public int? IdBirthPlace { get; set; }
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
        public bool IsBreastFeedingAtBirth { get; set; } = false;
        public bool IsBreastFeedingSixWeeks { get; set; } = false;
        public string? BreastFeedingNotes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public ICollection<TablePivotMaternalExperiencesThemesDTO>? MaternalExperiencesThemes { get; set; }

    }
}
