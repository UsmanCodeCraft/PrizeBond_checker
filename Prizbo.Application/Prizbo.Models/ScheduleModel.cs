namespace Prizbo.Models
{
    public class ScheduleModel : KeyedModel<int>
    {
        public int DenominationID { get; set; }
        public int CityID { get; set; }
        public int Date { get; set; }
        public int DrawNumber { get; set; }
    }
}
