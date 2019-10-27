using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Prizbo.Data.Maps;
using Prizbo.Entities;

namespace Prizbo.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
            //this.Configuration.LazyLoadingEnabled = false;
            //this.Configuration.ProxyCreationEnabled = false;
        }

        public DataContext()
        {

        }

        public DbSet<City> Cities { get; set; }

        public DbSet<Denomination> Denominations { get; set; }

        public DbSet<PrizeBond> PrizeBonds { get; set; }

        public DbSet<PrizeBondDrawResult> PrizeBondDrawResults { get; set; }

        public DbSet<Schedule> Schedules { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                //base.OnConfiguring(optionsBuilder);
                var connection = @"Server=34.205.134.163;Database=PrizboPK;uid=sa; pwd=Abc@!@#$%;";
                //var connection = @"Server=34.205.134.163;Database=PrizboPK;uid=sa;pwd=Abc@!@#$%;Trusted_Connection=True;ConnectRetryCount=0";
                optionsBuilder.UseSqlServer(connection);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            new CityMap(modelBuilder.Entity<City>());
            new DenominationMap(modelBuilder.Entity<Denomination>());
            new PrizeBondDrawResultMapping(modelBuilder.Entity<PrizeBondDrawResult>());
            new PrizeBondMap(modelBuilder.Entity<PrizeBond>());
            new ScheduleMapping(modelBuilder.Entity<Schedule>());
        }
    }
}
