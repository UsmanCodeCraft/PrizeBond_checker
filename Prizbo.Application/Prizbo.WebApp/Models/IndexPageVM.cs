using System.Collections.Generic;
using Prizbo.Entities;

namespace Prizbo.WebApp.Models
{
    public class IndexPageVM
    {
        public PrizeBond LastPrizeBond { get; set; }
        public IEnumerable<PrizeBond> LastPrizeBondDenominationDraws { get; set; }
}
}
