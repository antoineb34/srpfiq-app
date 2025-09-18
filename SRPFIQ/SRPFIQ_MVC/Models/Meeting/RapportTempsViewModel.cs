namespace SRPFIQ_MVC.Models.Meeting
{
    public class RapportTempsViewModel
    {
        public int IdRequest { get; set; }
        public List<string> Roles { get; set; }
        public int NbMeetings { get; set; }
        public int NbTextos { get; set; }
        public int NbDureeAppel { get; set; }
        public int NbDureeRDV { get; set; }
    }
}
