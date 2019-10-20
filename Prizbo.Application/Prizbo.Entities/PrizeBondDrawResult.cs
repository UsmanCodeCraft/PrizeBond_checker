namespace Prizbo.Entities
{
    public class PrizeBondDrawResult : KeyedEntityBase<int>
    {
        public int RewardType { get; set; }

        public string PrizeBondNumber { get; set; }

        public int PrizeBondID { get; set; }

        public PrizeBond PrizeBond { get; set; }
    }
}
