using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prizbo.Entities;

namespace Prizbo.Data.Maps
{
    public class ScheduleMapping : KeyedEntityBaseMap<Schedule, int>
    {
        public ScheduleMapping(EntityTypeBuilder<Schedule> builder): base(builder)
        {
            // Table Mapping
            builder.ToTable("Schedules");

            // Column Mappings
            builder.Property(t => t.CityID).HasColumnName("CityID");

            builder.Property(t => t.Date).HasColumnName("Date").HasColumnType("datetime2(7)");

            builder.Property(t => t.DenominationID).HasColumnName("DenominationID");

            builder.Property(t => t.DrawNumber).HasColumnName("DrawNumber");

            // Relationship Mappings
            builder.HasOne(s => s.City)
                .WithMany(s => s.Schedules)
                .HasPrincipalKey(s => s.Id)
                .HasForeignKey(s => s.CityID);

            builder.HasOne(s => s.Denomination)
                .WithMany(s => s.Schedules)
                .HasPrincipalKey(s => s.Id)
                .HasForeignKey(s => s.DenominationID);
        }
    }
}