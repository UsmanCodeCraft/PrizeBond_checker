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
        public string FirstWinnerBondNumber { get; set; }
        public int FirstWinnerBondPrize { get; set; }
        public List<string> SecondWinnderBondNumbers { get; set; }
        public int SecondWinnerBondPrize { get; set; }
        public List<string> ThirdWinnerBondNumbers { get; set; }
        public int ThirdWinnerBondPrize { get; set; }
    }
}
