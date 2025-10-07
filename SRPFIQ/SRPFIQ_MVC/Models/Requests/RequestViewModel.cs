using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.DTOs.Meetings;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Models.Users;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRPFIQ_MVC.Models.Request
{
    public class RequestViewModel
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(25)]
        public string FolioNumber { get; set; }

        [Required]
        [MaxLength(200)]
        [DisplayName("Nom")]
        public string FullName { get; set; }

        [MaxLength(200)]
        [DisplayName("Couverture médicale")]
        public string? MedicalCoverage { get; set; }

        [Required]
        [DisplayName("Demande reçue le")]
        public DateTime ReceivedRequestAt { get; set; }

        [MaxLength(50)]
        [DisplayName("Téléphone")]
        public string? PhoneNumber { get; set; }

        [MaxLength(255)]
        [EmailAddress]
        [DisplayName("Courriel")]
        public string? Email { get; set; }

        [MaxLength(500)]
        [DisplayName("Adresse")]
        public string? Address { get; set; }

        [MaxLength(20)]
        [DisplayName("Code postal")]
        public string? ZipCode { get; set; }

        [DisplayName("Date prévue d'accouchement")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = false)]
        public DateTime? EstimatedDeliveryDate { get; set; }

        [MaxLength(50)]
        [DisplayName("Nombre de grossesses")]
        public string? NbPregnancy { get; set; }

        [Required]
        [DisplayName("Est monoparentale")]
        public bool IsMonoparental { get; set; } = false;

        [MaxLength(50)]
        [DisplayName("Langue parlée")]
        public string? SpokenLanguage { get; set; }

        [MaxLength(50)]
        [DisplayName("Statut d'immigration")]
        public string? ImmigrationStatus { get; set; }

        [DisplayName("Nombre d'enfants")]
        public int? NbChilds { get; set; }

        [MaxLength(200)]
        [DisplayName("Âge des enfants")]
        public string? ChildsAge { get; set; }

        public int? IdUserClosedBy { get; set; }

        [ForeignKey("IdUserClosedBy")]
        public UserViewModel? UserClosedBy { get; set; }

        public DateTime? ClosedDate { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        [DisplayName("Date de modification")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime LastModifiedDate { get; set; }
        public ICollection<UserViewModel> Users { get; set; } = new List<UserViewModel>();

        [DisplayName("Date dernier suivi")]
        public DateTime? LastMeeting { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? IdStatus { get; set; }
        public List<MaternalExperiencesDTO>? MaternalExperiences { get; set; }
        public List<MeetingsDTO>? Meetings { get; set; } = new();
        public List<QuestionnaireAnswersDTO>? QuestionnaireAnswers { get; set; }

    }
}
