using SRPFIQ_ApplicationCore.DTO.QuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.Users;


namespace SRPFIQ_ApplicationCore.DTO.ChangeStatusRequest
{
    public class ChangeStatusRequestDTO
    {
        public int ID { get; set; }

        public DateTime? ClosedDate { get; set; }
        public int? IdUserClosedBy { get; set; }
    }
}
