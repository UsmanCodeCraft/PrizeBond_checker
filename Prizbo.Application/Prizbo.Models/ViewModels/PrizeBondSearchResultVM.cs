using Prizbo.Entities;
using System.Collections.Generic;

namespace Prizbo.Models.ViewModels
{
    public class PrizeBondSearchResultVM
    {
        public PrizeBondResult SearchAdditionalResult { get; set; }
        public IEnumerable<PrizeBondResult> SearchResult { get; set; }
    }
}
