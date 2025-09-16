using SRPFIQ_ApplicationCore.DTO.QuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.Users;


namespace SRPFIQ_ApplicationCore.DTO.CloseRequest
{
    public class CloseRequestDTO
    {
        public int ID { get; set; }

        public DateTime? ClosedDate { get; set; }  
    }
}
