using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prizbo.Entities;

namespace Prizbo.Data.Maps
{
    public class CityMap : KeyedEntityBaseMap<City, int>
    {
        public CityMap(EntityTypeBuilder<City> builder) : base(builder)
        {
            // Table Mappings
            builder.ToTable("Cities");

            // Column Mappings
            builder.Property(t => t.Name).HasColumnName("Name").HasMaxLength(150);
            builder.Property(t => t.ImageURL).HasColumnName("ImageURL").HasMaxLength(550);

            // Relationship Mappings
            builder.HasMany(s => s.PrizeBonds)
                .WithOne(s => s.City)
                .HasPrincipalKey(s => s.Id)
                .HasForeignKey(s => s.CityID);

            builder.HasMany(s => s.Schedules)
                .WithOne(s => s.City)
                .HasPrincipalKey(s => s.Id)
                .HasForeignKey(s => s.CityID);
        }
    }
}