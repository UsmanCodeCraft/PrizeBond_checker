namespace Prizbo.Models
{
    public class PrizeBondDrawResultModel : KeyedModel<int>
    {
        public int RewardType { get; set; }
        public int PrizeBondNumber { get; set; }
        public int PrizeBondID { get; set; }
    }
}
