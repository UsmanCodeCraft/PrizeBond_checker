using System.Collections.Generic;

namespace Prizbo.Entities
{
    public class Denomination: KeyedEntityBase<int>
    {
        public int Value { get; set; }

        public int FirstPrize { get; set; }

        public int SecondPrize { get; set; }

        public int ThirdPrize { get; set; }

        public int FirstPrizeCount { get; set; }

        public int SecondPrizeCount { get; set; }

        public int ThirdPrizeCount { get; set; }

        public string Name { get; set; }

        public IEnumerable<PrizeBond> PrizeBonds { get; set; }

        public IEnumerable<Schedule> Schedules { get; set; }

    }
}
