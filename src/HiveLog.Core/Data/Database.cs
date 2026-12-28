using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HiveLog.Core.Data;

/// <summary>
/// The only way to reach the database. Every operation gets its own short-lived context and
/// runs on a background thread, so the window never freezes while data is read or written.
/// </summary>
public class Database
{
    private readonly DbContextOptions<HiveLogContext> options;

    public Database(string filePath)
    {
        FilePath = filePath;
        var connectionString = new SqliteConnectionStringBuilder { DataSource = filePath }.ToString();
        options = new DbContextOptionsBuilder<HiveLogContext>().UseSqlite(connectionString).Options;
    }

    public string FilePath { get; }

    /// <summary>Creates the file on the first start and applies new migrations after an update.</summary>
    public Task InitializeAsync()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(FilePath))!);
        return RunAsync(db => db.Database.Migrate());
    }

    public Task<T> RunAsync<T>(Func<HiveLogContext, T> work) => Task.Run(() =>
    {
        using var db = new HiveLogContext(options);
        return work(db);
    });

    public Task RunAsync(Action<HiveLogContext> work) => Task.Run(() =>
    {
        using var db = new HiveLogContext(options);
        work(db);
    });

    /// <summary>
    /// Renames a file that cannot be opened, so the app can start with a new one.
    /// The old file is kept for rescue. Returns its new path.
    /// </summary>
    public string SetAsideDamagedFile()
    {
        SqliteConnection.ClearAllPools(); // Release the file handle first.
        var newPath = $"{FilePath}.damaged-{DateTime.Now:yyyyMMdd-HHmmss}";
        File.Move(FilePath, newPath);
        return newPath;
    }
}
