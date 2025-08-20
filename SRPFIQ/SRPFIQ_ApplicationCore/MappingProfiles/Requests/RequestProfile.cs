using AutoMapper;
<<<<<<<< HEAD:SRPFIQ/SRPFIQ_ApplicationCore/MappingProfiles/Requests/RequestProfile.cs
========
using SRPFIQ_ApplicationCore.DTO;
>>>>>>>> dev:SRPFIQ/SRPFIQ_ApplicationCore/MappingProfiles/RequestProfile.cs
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles.Requests
{
    public class RequestProfile : Profile
    {
        public RequestProfile()
        {
            CreateMap<Request, RequestDTO>();
            CreateMap<RequestDTO, Request>();
        }
    }
}