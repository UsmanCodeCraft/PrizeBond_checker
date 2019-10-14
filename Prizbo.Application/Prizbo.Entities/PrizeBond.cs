using System;

namespace Prizbo.Entities
{
    public class PrizeBond : KeyedEntityBase<int>
    {
        public DateTime DrawDate { get; set; }
        public int CityID { get; set; }
        public int DenominationID { get; set; }
        public int DrawNumber { get; set; }
    }
}
