using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prizbo.Entities;

namespace Prizbo.Data.Maps
{
    public class DenominationMap : KeyedEntityBaseMap<Denomination, int>
    {
        public DenominationMap(EntityTypeBuilder<Denomination> builder) : base(builder)
        {
            // Table Mapping
            builder.ToTable("Denominations");

            // Column Mappings
            builder.Property(t => t.FirstPrize).HasColumnName("FirstPrize");

            builder.Property(t => t.SecondPrize).HasColumnName("SecondPrize");

            builder.Property(t => t.ThirdPrize).HasColumnName("ThirdPrize");

            builder.Property(t => t.FirstPrizeCount).HasColumnName("FirstPrizeCount");

            builder.Property(t => t.SecondPrizeCount).HasColumnName("SecondPrizeCount");

            builder.Property(t => t.ThirdPrizeCount).HasColumnName("ThirdPrizeCount");

            builder.Property(t => t.Name).HasColumnName("Name");

            // Relationship Mapping
            builder.HasMany(s => s.PrizeBonds)
                .WithOne(s => s.Denomination)
                .HasPrincipalKey(s => s.Id)
                .HasForeignKey(s => s.DenominationID);

            builder.HasMany(s => s.Schedules)
                .WithOne(s => s.Denomination)
                .HasPrincipalKey(s => s.Id)
                .HasForeignKey(s => s.DenominationID);
                
        }
    }
}