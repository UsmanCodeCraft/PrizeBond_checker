using System.ComponentModel.DataAnnotations.Schema;

namespace Prizbo.Entities
{
    [NotMapped]
    public class PrizeBondDrawResultsModel
    {
        public int RewardType { get; set; }

        public int RewardAmount { get; set; }

        public string PrizeBondNumber { get; set; }
    }
}
