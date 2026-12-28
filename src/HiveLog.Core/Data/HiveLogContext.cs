using HiveLog.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HiveLog.Core.Data;

/// <summary>Entity Framework Core mapping between the model classes and the SQLite tables.</summary>
public class HiveLogContext(DbContextOptions<HiveLogContext> options) : DbContext(options)
{
    public DbSet<Apiary> Apiaries => Set<Apiary>();
    public DbSet<Hive> Hives => Set<Hive>();
    public DbSet<Inspection> Inspections => Set<Inspection>();
    public DbSet<Harvest> Harvests => Set<Harvest>();
    public DbSet<Treatment> Treatments => Set<Treatment>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configuration)
    {
        // Store enums as readable text ("Active") instead of numbers.
        configuration.Properties<HiveType>().HaveConversion<string>();
        configuration.Properties<HiveStatus>().HaveConversion<string>();
        configuration.Properties<HoneyType>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        // The required foreign keys (ApiaryId, HiveId) give one-to-many relations with cascade delete.
        // NOCASE makes "v-01" and "V-01" the same value for the unique index.
        model.Entity<Apiary>().Property(a => a.Name).UseCollation("NOCASE");
        model.Entity<Apiary>().HasIndex(a => a.Name).IsUnique();
        model.Entity<Hive>().Property(h => h.Code).UseCollation("NOCASE");
        model.Entity<Hive>().HasIndex(h => h.Code).IsUnique();
    }
}
