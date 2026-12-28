using HiveLog.Core.Models;

namespace HiveLog.Core.Services;

/// <summary>Invented example data for two seasons, so a new user can try every page at once.</summary>
public static class SampleData
{
    public static List<Apiary> Create(DateOnly today)
    {
        var random = new Random(2026); // Fixed seed: the example looks the same on every computer.
        return
        [
            CreateApiary("Vodno Slope", "Skopje", 41.965, 21.394, "V", 5, random, today),
            CreateApiary("Šar Foothills", "Tetovo", 42.010, 20.953, "S", 4, random, today),
            CreateApiary("Lake Garden", "Ohrid", 41.117, 20.802, "L", 4, random, today)
        ];
    }

    private static Apiary CreateApiary(string name, string location, double latitude, double longitude,
        string codePrefix, int hiveCount, Random random, DateOnly today)
    {
        var apiary = new Apiary { Name = name, Location = location, Latitude = latitude, Longitude = longitude };
        for (var number = 1; number <= hiveCount; number++)
            apiary.Hives.Add(CreateHive($"{codePrefix}-{number:00}", number, random, today));
        return apiary;
    }

    private static Hive CreateHive(string code, int number, Random random, DateOnly today)
    {
        var firstYear = today.Year - 1;
        var hive = new Hive
        {
            Code = code,
            Type = (HiveType)random.Next(3),
            Status = number == 4 ? HiveStatus.Lost : HiveStatus.Active,
            QueenYear = firstYear - 1 + random.Next(3),
            InstalledOn = new DateOnly(firstYear, 3, 10 + number),
            Notes = number == 1 ? "Strongest colony, used for raising queens." : ""
        };
        hive.QueenYear = Math.Min(hive.QueenYear, today.Year);

        var lastYear = hive.Status == HiveStatus.Active ? today.Year : firstYear;
        for (var year = firstYear; year <= lastYear; year++)
            AddSeason(hive, year, random);

        // The current year is not over yet, so drop everything that would lie in the future.
        hive.Inspections.RemoveAll(i => i.Date > today);
        hive.Harvests.RemoveAll(h => h.Date > today);
        hive.Treatments.RemoveAll(t => t.Date > today);
        return hive;
    }

    /// <summary>One year: inspections from April to autumn, three honey flows, then mite treatment.</summary>
    private static void AddSeason(Hive hive, int year, Random random)
    {
        var frames = 5 + random.Next(4);
        for (var date = new DateOnly(year, 4, 2 + random.Next(8)); date.Month < 10; date = date.AddDays(14 + random.Next(8)))
        {
            frames = Math.Clamp(frames + (date.Month < 7 ? random.Next(0, 4) : random.Next(-3, 1)), 3, 20);
            hive.Inspections.Add(new Inspection
            {
                Date = date,
                FramesOfBees = frames,
                QueenSeen = random.Next(100) < 75,
                MitesInSample = date.Month >= 6 && random.Next(3) == 0 ? random.Next(1, 10) : null
            });
        }
        hive.Inspections.Add(new Inspection
        {
            Date = new DateOnly(year, 11, 1 + random.Next(28)),
            FramesOfBees = Math.Max(3, frames - 2),
            QueenSeen = random.Next(100) < 60,
            MitesInSample = random.Next(0, 13),
            Notes = "Winter check, food stores are fine."
        });

        AddHarvest(hive, new DateOnly(year, 5, 22 + random.Next(9)), HoneyType.Acacia, 6 + random.NextDouble() * 9);
        AddHarvest(hive, new DateOnly(year, 6, 20 + random.Next(10)), HoneyType.Linden, 5 + random.NextDouble() * 8);
        AddHarvest(hive, new DateOnly(year, 7, 15 + random.Next(14)),
            random.Next(2) == 0 ? HoneyType.Meadow : HoneyType.Chestnut, 4 + random.NextDouble() * 10);

        hive.Treatments.Add(new Treatment
        {
            Date = new DateOnly(year, 8, 12 + random.Next(10)),
            Product = "Formic acid",
            WithdrawalDays = 21,
            Notes = "After the last harvest."
        });
    }

    private static void AddHarvest(Hive hive, DateOnly date, HoneyType type, double kilograms) =>
        hive.Harvests.Add(new Harvest { Date = date, HoneyType = type, Kilograms = Math.Round(kilograms, 1) });
}
