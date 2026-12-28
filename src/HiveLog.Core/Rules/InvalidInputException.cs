namespace HiveLog.Core.Rules;

/// <summary>Thrown by the services when data must not be saved. Nothing has been changed when it is thrown.</summary>
public class InvalidInputException(IReadOnlyList<ValidationError> errors)
    : Exception(string.Join(Environment.NewLine, errors.Select(e => e.Message)))
{
    public IReadOnlyList<ValidationError> Errors { get; } = errors;

    public InvalidInputException(string message) : this([new ValidationError("", message)])
    {
    }
}
