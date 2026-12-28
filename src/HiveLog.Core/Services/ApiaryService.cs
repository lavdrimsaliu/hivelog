using HiveLog.Core.Data;
using HiveLog.Core.Dtos;
using HiveLog.Core.Models;
using HiveLog.Core.Rules;

namespace HiveLog.Core.Services;

public class ApiaryService(Database database) : EntityService<Apiary>(database)
{
    public Task<List<ApiaryRow>> GetRowsAsync() => Database.RunAsync(db => db.Apiaries
        .OrderBy(a => a.Name)
        .Select(a => new ApiaryRow
        {
            Id = a.Id,
            Name = a.Name,
            Location = a.Location,
            Latitude = a.Latitude,
            Longitude = a.Longitude,
            Notes = a.Notes,
            ActiveHives = a.Hives.Count(h => h.Status == HiveStatus.Active),
            AllHives = a.Hives.Count,
            HoneyTotal = a.Hives.SelectMany(h => h.Harvests).Sum(h => h.Kilograms)
        })
        .ToList());

    protected override IEnumerable<ValidationError> CheckRules(HiveLogContext db, Apiary apiary)
    {
        // Compared in C#, because SQLite ignores upper/lower case only for the letters A-Z.
        var otherNames = db.Apiaries.Where(a => a.Id != apiary.Id).Select(a => a.Name).ToList();
        if (otherNames.Contains(apiary.Name, StringComparer.CurrentCultureIgnoreCase))
            yield return new(nameof(Apiary.Name), $"There is already an apiary called \"{apiary.Name}\".");
    }
}
