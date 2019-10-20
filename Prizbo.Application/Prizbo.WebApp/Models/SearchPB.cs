using System.Collections.Generic;

namespace Prizbo.WebApp.Models
{
    public class SearchPB
    {
        public int DenominationID { get; set; }
        public int DrawNumber { get; set; }
        public IEnumerable<string> PrizeBondNumbers { get; set; }
    }
}