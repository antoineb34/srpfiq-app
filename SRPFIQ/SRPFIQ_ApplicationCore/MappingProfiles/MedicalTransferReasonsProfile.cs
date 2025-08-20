using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.MedicalTransferReasonsDTO;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class MedicalTransferReasonsProfile : Profile
    {
        public MedicalTransferReasonsProfile()
        {
            CreateMap<MedicalTransferReasons, MedicalTransferReasonsDTO>();
            CreateMap<MedicalTransferReasonsDTO, MedicalTransferReasons>();
        }
    }
}
