using System;

namespace Prizbo.Entities
{
    public class Schedule: KeyedEntityBase<int>
    {
        public int DenominationID { get; set; }

        public int CityID { get; set; }

        public DateTime Date { get; set; }

        public int DrawNumber { get; set; }

        public Denomination Denomination { get; set; }

        public City City { get; set; }
    }
}
