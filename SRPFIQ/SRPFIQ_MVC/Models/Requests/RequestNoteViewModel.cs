using SRPFIQ_MVC.DTOs;
using SRPFIQ_MVC.DTOs.Requests;
using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_MVC.Models.Requests
{
    public class RequestNoteViewModel
    {
        public int ID { get; set; }

        public int IdRequest { get; set; }

        public RequestDTO? Request { get; set; }

        public int IdUser { get; set; }

        public UserDTO? User { get; set; }

        [Required]
        public string Note { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime LastModifiedDate { get; set; }
    }
}
