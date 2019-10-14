using System;

namespace Prizbo.Models
{
    public class PrizeBondModel : KeyedModel<int>
    {
        public DateTime DrawDate { get; set; }
        public int CityID { get; set; }
        public int DenominationID { get; set; }
        public int DrawNumber { get; set; }
    }
}
