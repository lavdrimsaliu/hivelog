using HiveLog.Core.Data;
using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.App;

/// <summary>
/// Creates every service once. The forms receive this object in their constructor,
/// so no form has to know how a service or the database is built.
/// </summary>
public class AppServices
{
    public AppServices(string dataFolder)
    {
        Database = new Database(Path.Combine(dataFolder, "hivelog.db"));
        Settings = new SettingsService(Path.Combine(dataFolder, "settings.json"));
        Apiaries = new ApiaryService(Database);
        Hives = new HiveService(Database);
        Inspections = new RecordService<Inspection>(Database);
        Harvests = new HarvestService(Database);
        Treatments = new TreatmentService(Database);
        Statistics = new StatisticsService(Database);
        Backup = new BackupService(Database);
        Weather = new WeatherService(new HttpClient { Timeout = TimeSpan.FromSeconds(10) });
    }

    public Database Database { get; }
    public SettingsService Settings { get; }
    public ApiaryService Apiaries { get; }
    public HiveService Hives { get; }
    public RecordService<Inspection> Inspections { get; }
    public HarvestService Harvests { get; }
    public TreatmentService Treatments { get; }
    public StatisticsService Statistics { get; }
    public BackupService Backup { get; }
    public WeatherService Weather { get; }
}
