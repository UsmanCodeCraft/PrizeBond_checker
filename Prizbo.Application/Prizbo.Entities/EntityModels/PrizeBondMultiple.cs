using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prizbo.Entities
{
    [NotMapped]
    public class PrizeBondMultiple
    {
        public IEnumerable<PrizeBondResult> SearchDataResult { get; set; }
        public IEnumerable<PrizeBondResult> SearchDonminationDrawRecords { get; set; }

    }
}
