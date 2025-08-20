using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SRPFIQ_ApplicationCore.DTO.BirthPlacesDTO
{
    public class BirthPlacesDTO
    {
        public int ID {  get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }
}
