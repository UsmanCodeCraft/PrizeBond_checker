using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prizbo.Entities;

namespace Prizbo.Data.Maps
{
    public class PrizeBondDrawResultMapping: KeyedEntityBaseMap<PrizeBondDrawResult, int>
    {
        public PrizeBondDrawResultMapping(EntityTypeBuilder<PrizeBondDrawResult> builder): base(builder)
        {
            // Table Mapping
            builder.ToTable("PrizeBondDrawResults");

            // Column Mappings
            builder.Property(t => t.PrizeBondID).HasColumnName("PrizeBondID");

            builder.Property(t => t.PrizeBondNumber).HasColumnName("PrizeBondNumber").HasMaxLength(6);

            builder.Property(t => t.RewardType).HasColumnName("RewardType");

            // Relationship Mapping
            builder.HasOne(s => s.PrizeBond)
                .WithMany(s => s.DrawResults)
                .HasPrincipalKey(s=>s.Id)
                .HasForeignKey(s => s.PrizeBondID);
        }
    }
}