using HiveLog.Core.Dtos;

namespace HiveLog.App.Infrastructure;

/// <summary>One line of a ComboBox: the text the user sees and the value behind it.</summary>
public record Option(string Text, object? Value)
{
    public static IEnumerable<Option> FromEnum<T>() where T : struct, Enum =>
        Enum.GetValues<T>().Select(value => new Option(value.ToLabel(), value));

    public override string ToString() => Text; // The ComboBox shows this.
}

public static class ComboBoxExtensions
{
    /// <summary>Fills the box and keeps the current choice when it still exists. Otherwise selects the first line.</summary>
    public static void ShowOptions(this ComboBox box, IEnumerable<Option> options)
    {
        var previous = box.SelectedItem;
        box.Items.Clear();
        box.Items.AddRange(options.ToArray<object>());
        box.SelectedItem = previous;
        if (box.SelectedIndex < 0 && box.Items.Count > 0)
            box.SelectedIndex = 0;
    }

    public static void SelectValue(this ComboBox box, object value) =>
        box.SelectedItem = box.Items.Cast<Option>().FirstOrDefault(option => Equals(option.Value, value));

    public static T? SelectedOption<T>(this ComboBox box) => box.SelectedItem is Option { Value: T value } ? value : default;
}
