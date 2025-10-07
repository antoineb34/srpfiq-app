using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class DataSourceOptionsProfile: Profile
    {
        public DataSourceOptionsProfile() {
            CreateMap<QuestionnaireDataSourceOptions, QuestionnaireDataSourceOptionsDto>();
            CreateMap<QuestionnaireDataSourceOptionsDto, QuestionnaireDataSourceOptions>();
        }
    }
}
