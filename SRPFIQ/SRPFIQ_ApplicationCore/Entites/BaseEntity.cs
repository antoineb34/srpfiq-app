using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_ApplicationCore.Entites
{

    public abstract class BaseEntity
    {
        [Key]
        public int ID { get; set; }
    }
}