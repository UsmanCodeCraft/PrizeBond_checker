using System.Collections.Generic;
using Prizbo.Entities;

namespace Prizbo.WebApp.Models
{
    public class IndexPageVM
    {
        public PrizeBond LastPrizeBond { get; set; }
        public IEnumerable<PrizeBond> LastPrizeBondDenominationDraws { get; set; }
        public IEnumerable<Schedule> PreviousSchedules { get; set; }
        public IEnumerable<Schedule> NextSchedules { get; set; }
        public Schedule LastScheduled { get; set; }
        public Schedule NextScheduled { get; set; }
    }
}
