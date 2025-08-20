using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.MedicalNotes;
using SRPFIQ_ApplicationCore.DTO.MedicalNotesCreate;
using SRPFIQ_ApplicationCore.DTO.MedicalNotesUpdate;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class MedicalNoteProfile : Profile
    {
        public MedicalNoteProfile()
        {
            CreateMap<MedicalNotes, MedicalNotesDTO>();
            CreateMap<MedicalNotesDTO, MedicalNotes>();

            CreateMap<MedicalNotes, CreateMedicalNotesDTO>();
            CreateMap<CreateMedicalNotesDTO, MedicalNotes>();

            CreateMap<MedicalNotes, UpdateMedicalNotesDTO>();
            CreateMap<UpdateMedicalNotesDTO, MedicalNotes>();
        }
    }
}
