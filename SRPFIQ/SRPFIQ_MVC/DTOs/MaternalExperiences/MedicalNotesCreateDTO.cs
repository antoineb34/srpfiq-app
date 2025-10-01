using SRPFIQ_MVC.DTOs.Requests;

namespace SRPFIQ_MVC.DTOs.MedicalNotesCreate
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
