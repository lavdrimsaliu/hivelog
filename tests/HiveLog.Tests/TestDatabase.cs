using HiveLog.Core.Data;
using HiveLog.Core.Models;
using HiveLog.Core.Services;
using Microsoft.Data.Sqlite;

namespace HiveLog.Tests;

/// <summary>
/// Base class for tests that need a real database. xUnit creates one object per test,
/// so every test works in its own temporary folder and cannot disturb the others.
/// </summary>
public abstract class TestDatabase : IAsyncLifetime
{
    protected static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    protected string Folder { get; } = Path.Combine(Path.GetTempPath(), "HiveLogTests", Guid.NewGuid().ToString("N"));
    protected Database Database { get; }

    protected TestDatabase() => Database = new Database(Path.Combine(Folder, "test.db"));

    public Task InitializeAsync() => Database.InitializeAsync();

    public Task DisposeAsync()
    {
        SqliteConnection.ClearAllPools();
        Directory.Delete(Folder, recursive: true);
        return Task.CompletedTask;
    }

    protected async Task<Apiary> AddApiaryAsync(string name = "Garden")
    {
        var apiary = new Apiary { Name = name, Latitude = 42, Longitude = 21 };
        await new ApiaryService(Database).SaveAsync(apiary);
        return apiary;
    }

    protected async Task<Hive> AddHiveAsync(int apiaryId, string code = "G-01")
    {
        var hive = NewHive(apiaryId, code);
        await new HiveService(Database).SaveAsync(hive);
        return hive;
    }

    protected static Hive NewHive(int apiaryId, string code) => new()
    {
        ApiaryId = apiaryId, Code = code, QueenYear = Today.Year, InstalledOn = Today.AddDays(-300)
    };
}
