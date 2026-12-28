using HiveLog.Core.Data;
using HiveLog.Core.Models;
using HiveLog.Core.Rules;

namespace HiveLog.Core.Services;

/// <summary>Service for the journal of a hive. Works for every kind of record.</summary>
public class RecordService<T>(Database database) : EntityService<T>(database) where T : HiveRecord
{
    public Task<List<T>> GetForHiveAsync(int hiveId) => Database.RunAsync(db => db.Set<T>()
        .Where(r => r.HiveId == hiveId)
        .OrderByDescending(r => r.Date).ThenByDescending(r => r.Id)
        .ToList());

    protected override IEnumerable<ValidationError> CheckRules(HiveLogContext db, T record)
    {
        if (db.Hives.Find(record.HiveId) is not { } hive)
            yield return new("", "This hive no longer exists.");
        else if (RecordRules.CheckHiveExistedThen(record, hive) is { } error)
            yield return error;
    }
}

/// <summary>A harvest is also checked against all treatments of the hive.</summary>
public class HarvestService(Database database) : RecordService<Harvest>(database)
{
    protected override IEnumerable<ValidationError> CheckRules(HiveLogContext db, Harvest harvest)
    {
        var treatments = db.Treatments.Where(t => t.HiveId == harvest.HiveId).ToList();
        return base.CheckRules(db, harvest)
            .Concat(treatments.Select(t => RecordRules.CheckWaitingTime(harvest, t)).OfType<ValidationError>());
    }
}

/// <summary>A treatment is also checked against all harvests of the hive.</summary>
public class TreatmentService(Database database) : RecordService<Treatment>(database)
{
    protected override IEnumerable<ValidationError> CheckRules(HiveLogContext db, Treatment treatment)
    {
        var harvests = db.Harvests.Where(h => h.HiveId == treatment.HiveId).ToList();
        return base.CheckRules(db, treatment)
            .Concat(harvests.Select(h => RecordRules.CheckWaitingTime(h, treatment)).OfType<ValidationError>());
    }
}
