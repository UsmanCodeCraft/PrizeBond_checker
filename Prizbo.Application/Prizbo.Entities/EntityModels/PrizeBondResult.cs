using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Globalization;
using Prizbo.Common;

namespace Prizbo.Entities
{
    [NotMapped]
    public class PrizeBondResult
    {
        public PrizeBondResult(SqlDataReader reader)
        {
            DrawDate = Convert.ToDateTime(reader["DrawDate"]);
            DrawLocation = reader["DrawLocation"].ToString();
            DrawNumber = (int)reader["DrawNumber"];
            PrizeBondNumber = reader["PrizeBondNumber"].ToString();
            PrizeBondPosition = (int)reader["PrizeBondPosition"];
            PrizeBondRewardAmount = (int)reader["PrizeBondRewardAmount"];
            PrizeBondPositionFormatted = PrizeBondPosition.OrdinalToString();
            DrawDateFormatted = DrawDate.ToString("dd MMMM yyyy");
            PrizeBondRewardAmountFormatted = PrizeBondRewardAmount.ToString("C", new CultureInfo("ur-PK"));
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

        public int DenominationID { get; set; }

        public IEnumerable<PrizeBondDrawResultsModel> PrizeBondDrawResultModels { get; set; }
    }
}
