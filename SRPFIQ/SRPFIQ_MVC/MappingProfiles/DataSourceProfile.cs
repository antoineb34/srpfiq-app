using AutoMapper;
using SRPFIQ_MVC.DTOs.Questionnaire;
using SRPFIQ_MVC.Models.Questionnaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_MVC.MappingProfiles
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
