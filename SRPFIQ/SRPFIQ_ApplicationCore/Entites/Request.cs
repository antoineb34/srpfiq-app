using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class Request : BaseEntity, IAuditable
    {
        [Required]
        [MaxLength(25)]
        public string FolioNumber { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; }

        [MaxLength(200)]
        public string? MedicalCoverage { get; set; }

        [Required]
        public DateTime ReceivedRequestAt { get; set; }

        [MaxLength(50)]
        public string? PhoneNumber { get; set; }

        [MaxLength(255)]
        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(20)]
        public string? ZipCode { get; set; }

        public DateTime? EstimatedDeliveryDate { get; set; }

        [MaxLength(50)]
        public string? NbPregnancy { get; set; }

        [Required]
        public bool IsMonoparental { get; set; } = false;

        [MaxLength(50)]
        public string? SpokenLanguage { get; set; }

        [MaxLength(50)]
        public string? ImmigrationStatus { get; set; }

        public int? NbChilds { get; set; }

        [MaxLength(200)]
        public string? ChildsAge { get; set; }

        public int? IdUserClosedBy { get; set; }

        [ForeignKey("IdUserClosedBy")]
        public User? UserClosedBy { get; set; }

        public DateTime? ClosedDate { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public DateTime LastModifiedDate { get; set; }
        public ICollection<User> Users { get; set; } = new List<User>();
        [NotMapped]
        public DateTime? LastMeeting { get; set; }
        public ICollection<MaternalExperiences> MaternalExperiences { get; set; }
        public ICollection<Meetings>? Meetings { get; set; } = new List<Meetings>();
        public ICollection<QuestionnaireAnswers>? QuestionnaireAnswers { get; set; }

    }
}
