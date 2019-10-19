using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prizbo.Entities
{
    [NotMapped]
    public class PrizeBondResult
    {
        public int PrizeBondNumber { get; set; }

        public int PrizeBondPosition { get; set; }

        public int PrizeBondRewardAmount { get; set; }

        public string DrawLocation { get; set; }

        public int DrawNumber { get; set; }

        public DateTime DrawDate { get; set; }
    }
}
