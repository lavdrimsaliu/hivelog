using HiveLog.Core.Rules;

namespace HiveLog.Core.Models;

/// <summary>One opening of a hive: how strong the colony is and how many mites it has.</summary>
public class Inspection : HiveRecord
{
    public const int MaxFrames = 40;

    /// <summary>A mite test washes half a cup of bees, which is about 300 bees.</summary>
    public const int BeesInSample = 300;

    /// <summary>Colony strength: number of frames covered with bees.</summary>
    public int FramesOfBees { get; set; }
    public bool QueenSeen { get; set; }

    /// <summary>Varroa mites counted in the sample, or null when no test was made.</summary>
    public int? MitesInSample { get; set; }

    /// <summary>Mites per 100 bees, or null when no test was made.</summary>
    public double? MitePercent => MitesInSample * 100.0 / BeesInSample;

    public override IEnumerable<ValidationError> Validate(DateOnly today)
    {
        foreach (var error in base.Validate(today))
            yield return error;

        if (FramesOfBees is < 0 or > MaxFrames)
            yield return new(nameof(FramesOfBees), $"Frames of bees must be between 0 and {MaxFrames}.");

        if (MitesInSample is < 0 or > BeesInSample)
            yield return new(nameof(MitesInSample), $"The mite count must be between 0 and {BeesInSample}.");
    }
}
