using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Globalization;

using Prizbo.Common;

using static Prizbo.Common.Common;

namespace Prizbo.Entities
{
    [NotMapped]
    public class PrizeBondResult
    {
        /// <summary>
        /// Default public constructor
        /// </summary>
        public PrizeBondResult()
        {

        }

        /// <summary>
        /// Public constructor which fills properties values from SQL Reader
        /// </summary>
        /// <param name="reader">SQL Data Reader pointing to data stream</param>
        public PrizeBondResult(SqlDataReader reader)
        {
            DrawDate = Convert.ToDateTime(reader["DrawDate"]);
            DrawLocation = reader["DrawLocation"].ToString();
            DrawNumber = (int)reader["DrawNumber"];
            PrizeBondNumber = reader["PrizeBondNumber"].ToString();
            PrizeBondPosition = (int)reader["PrizeBondPosition"];
            PrizeBondRewardAmount = (int)reader["PrizeBondRewardAmount"];
            PrizeBondPositionFormatted = PrizeBondPosition.OrdinalToString();
            DrawDateFormatted = DrawDate.ToString(DEFAULT_DATE_FORMAT);
            PrizeBondRewardAmountFormatted = PrizeBondRewardAmount.ToString("C", new CultureInfo(DEFAULT_CURRENCY_CULTURE));
        }

        [DisplayName("Bond No.")]
        public string PrizeBondNumber { get; set; }

        [DisplayName("Prize Category")]
        public int PrizeBondPosition { get; set; }

        public string PrizeBondPositionFormatted { get; set; }

        [DisplayName("Prize Amount")]
        public int PrizeBondRewardAmount { get; set; }

        public string PrizeBondRewardAmountFormatted { get; set; }

        [DisplayName("Draw Place")]
        public string DrawLocation { get; set; }

        [DisplayName("Draw No.")]
        public int DrawNumber { get; set; }

        [DisplayName("Draw Date")]
        public DateTime DrawDate { get; set; }

        public string DrawDateFormatted { get; set; }

    }
}
