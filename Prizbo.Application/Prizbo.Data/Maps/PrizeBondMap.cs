using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prizbo.Entities;

namespace Prizbo.Data.Maps
{
    public class PrizeBondMap : KeyedEntityBaseMap<PrizeBond, int>
    {
        public PrizeBondMap(EntityTypeBuilder<PrizeBond> builder) : base(builder)
        {
            // Table Mapping
            builder.ToTable("PrizeBonds");

            // Column Mappings
            builder.Property(t => t.CityID).HasColumnName("CityID");

            builder.Property(t => t.DenominationID).HasColumnName("DenominationID");

            builder.Property(t => t.DrawDate).HasColumnName("DrawDate").HasColumnType("datetime2(7)");

            builder.Property(t => t.DrawNumber).HasColumnName("DrawNumber");

            // Relationship Mapping
            builder.HasOne(s => s.City)
                .WithMany(s => s.PrizeBonds)
                .HasPrincipalKey(s=>s.Id)
                .HasForeignKey(s => s.CityID);

            builder.HasOne(s => s.Denomination)
                .WithMany(s => s.PrizeBonds)
                .HasPrincipalKey(s => s.Id)
                .HasForeignKey(s => s.DenominationID);

            builder.HasMany(s => s.DrawResults)
                .WithOne(s=>s.PrizeBond)
                .HasPrincipalKey(s => s.Id)
                .HasForeignKey(s => s.PrizeBondID);
        }
    }
}