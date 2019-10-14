using System;
using System.Collections.Generic;
using System.Text;

namespace PrizeBondReader
{
    public class PrizeBond
    {
        public int DrawBondValue { get; set; }
        public string DrawCity { get; set; }
        public int DrawNumber { get; set; }
        public DateTime DrawDate { get; set; }
        public int FirstWinnerBondNumber { get; set; }
        public int FirstWinnerBondPrize { get; set; }
        public List<int> SecondWinnderBondNumbers { get; set; }
        public int SecondWinnerBondPrize { get; set; }
        public List<int> ThirdWinnerBondNumbers { get; set; }
        public int ThirdWinnerBondPrize { get; set; }
    }
}
