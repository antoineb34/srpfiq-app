using SRPFIQ_ApplicationCore.DTO.QuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.Users;


namespace SRPFIQ_ApplicationCore.DTO.Requests
{
    public class RequestDTO
    {
        public int ID { get; set; }

        public string FolioNumber { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string? MedicalCoverage { get; set; }

        public DateTime ReceivedRequestAt { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public string? Address { get; set; }

        public string? ZipCode { get; set; }

        public DateTime? EstimatedDeliveryDate { get; set; }

        public string? NbPregnancy { get; set; }

        public bool IsMonoparental { get; set; } = false;

        public string? SpokenLanguage { get; set; }

        public string? ImmigrationStatus { get; set; }

        public int? NbChilds { get; set; }

        public string? ChildsAge { get; set; }

        public int? IdUserClosedBy { get; set; }

        public UserDTO? UserClosedBy { get; set; }

        public DateTime? ClosedDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime LastModifiedDate { get; set; }

        public List<UserDTO> Users { get; set; } = new List<UserDTO>();
        public DateTime? BirthDate { get; set; }
        public DateTime? LastMeeting { get; set; }
        public int? IdStatus { get; set; }
        public List<MaternalExperiencesDTO>? MaternalExperiences { get; set; } = new();
        public List<MeetingsDTO>? Meetings { get; set; } = new();

        public List<QuestionnaireAnswersDTO>? QuestionnaireAnswers { get; set; } = new();
    }
}
