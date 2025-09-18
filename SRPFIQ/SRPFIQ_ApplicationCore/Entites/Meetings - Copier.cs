using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Entites
{
    public class MeetingsStats : BaseEntity
    {
        public int NbMeetings { get; set; }
        public int NbTextos { get; set; }
        public int NbDureeAppel { get; set; }
        public int NbDureeRDV { get; set; }
    }
}
