using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiences;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class MedicalNoteProfile : Profile
    {
        public MedicalNoteProfile()
        {
            CreateMap<MedicalNotes, MedicalNotesDTO>();
            CreateMap<MedicalNotesDTO, MedicalNotes>();
        }
    }
}
