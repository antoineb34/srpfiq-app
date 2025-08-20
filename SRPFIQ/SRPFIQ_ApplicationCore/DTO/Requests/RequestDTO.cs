using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.DTO.Requests
{
    public class RequestDTO
    {
        public int ID { get; set; }

        public string FolioNumber { get; set; }

        public string FullName { get; set; }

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

        public User? UserClosedBy { get; set; }

        public DateTime? ClosedDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime LastModifiedDate { get; set; }
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
