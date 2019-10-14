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
        }
    }
}