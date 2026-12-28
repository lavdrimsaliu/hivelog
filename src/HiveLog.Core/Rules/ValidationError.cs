namespace HiveLog.Core.Rules;

/// <summary>One problem with user input. Field is the property name, so a form can mark the right box.</summary>
public record ValidationError(string Field, string Message);
