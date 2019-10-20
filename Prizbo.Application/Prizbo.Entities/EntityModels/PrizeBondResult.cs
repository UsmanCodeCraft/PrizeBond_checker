using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Prizbo.Common;

namespace Prizbo.Entities
{
    [NotMapped]
    public class PrizeBondResult
    {
        [DisplayName("Bond No.")]
        public string PrizeBondNumber { get; set; }

        [DisplayName("Prize Category")]
        public int PrizeBondPosition { get; set; }

        [DisplayName("Prize Amount")]
        public int PrizeBondRewardAmount { get; set; }

        [DisplayName("Draw Place")]
        public string DrawLocation { get; set; }

        [DisplayName("Draw No.")]
        public int DrawNumber { get; set; }

        [DisplayName("Draw Date")]
        public DateTime DrawDate { get; set; }
    }
}
