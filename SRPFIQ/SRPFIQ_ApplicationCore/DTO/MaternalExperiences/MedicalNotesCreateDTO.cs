using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.DTO.MedicalNotesCreate
{
    public class CreateMedicalNotesDTO
    {
        public int IdRequest { get; set; }
        public int IdUser { get; set; }
        public DateTime EventDate { get; set; }
        public string Description { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }

    }
}
