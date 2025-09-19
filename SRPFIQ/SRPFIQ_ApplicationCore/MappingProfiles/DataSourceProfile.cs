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
    public class DataSourceProfile: Profile
    {
        public DataSourceProfile()
        {
            CreateMap<QuestionnaireDataSources, QuestionnaireDataSourceDTO>();
            CreateMap<QuestionnaireDataSourceDTO, QuestionnaireDataSources>();
        }
    }
}
