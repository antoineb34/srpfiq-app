using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.DTO.Users;

namespace SRPFIQ_ApplicationCore.DTO.MedicalNotes
{
    public class MedicalNotesDTO
    {
        public int ID {  get; set; }
        public int IdRequest { get; set; }
        public RequestDTO Request { get; set; }
        public int IdUser { get; set; }
        public UserDTO User { get; set; }
        public DateTime EventDate { get; set; }
        public string Description { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
    }
}
