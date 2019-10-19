using System;
using System.Collections.Generic;

namespace Prizbo.Entities
{
    public class PrizeBond : KeyedEntityBase<int>
    {
        public DateTime DrawDate { get; set; }

        public int CityID { get; set; }

        public int DenominationID { get; set; }

        public int DrawNumber { get; set; }

        public City City { get; set; }

        public Denomination Denomination { get; set; }

        public IEnumerable<PrizeBondDrawResult> DrawResults { get; set; }
    }
}
