using HiveLog.Core.Rules;

namespace HiveLog.Core.Models;

/// <summary>Base class of everything that is stored in the database.</summary>
public abstract class Entity
{
    public const int MaxNotesLength = 500;

    /// <summary>Primary key. 0 means "not saved yet".</summary>
    public int Id { get; set; }

    /// <summary>
    /// Checks the values of this one object. Returns one friendly message per problem;
    /// an empty result means the object is valid.
    /// </summary>
    public abstract IEnumerable<ValidationError> Validate(DateOnly today);
}
