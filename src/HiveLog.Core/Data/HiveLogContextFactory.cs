using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HiveLog.Core.Data;

/// <summary>Only used by the "dotnet ef migrations" command while developing.</summary>
public class HiveLogContextFactory : IDesignTimeDbContextFactory<HiveLogContext>
{
    public HiveLogContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<HiveLogContext>().UseSqlite("Data Source=design-time.db").Options);
}
