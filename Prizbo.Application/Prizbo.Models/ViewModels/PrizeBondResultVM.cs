using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Prizbo.Models.ViewModels
{
    public class PrizeBondResultVM
    {
        [DisplayName("Bond No.")]
        public int PrizeBondNumber { get; set; }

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
