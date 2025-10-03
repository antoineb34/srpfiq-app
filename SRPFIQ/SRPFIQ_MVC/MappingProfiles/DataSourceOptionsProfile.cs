using AutoMapper;
using SRPFIQ_MVC.DTO.Questionnaire;
using SRPFIQ_MVC.Models.Questionnaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_MVC.MappingProfiles
{
    public class DataSourceOptionsProfile: Profile
    {
        public DataSourceOptionsProfile() {
            CreateMap<QuestionnaireDataSourceOptions, QuestionnaireDataSourceOptionsDto>();
            CreateMap<QuestionnaireDataSourceOptionsDto, QuestionnaireDataSourceOptions>();
        }
    }
}
