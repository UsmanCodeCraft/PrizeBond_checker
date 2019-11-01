using System.Collections.Generic;

namespace Prizbo.Entities
{
    public class City: KeyedEntityBase<int>
    {
        public string Name { get; set; }
        public string ImageURL { get; set; }


        public IEnumerable<PrizeBond> PrizeBonds { get; set; }

        public IEnumerable<Schedule> Schedules { get; set; }
    }
}
