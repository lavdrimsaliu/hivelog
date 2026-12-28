using System.Runtime.InteropServices;

namespace HiveLog.App.Infrastructure;

/// <summary>The colours of one theme.</summary>
public record Palette(
    bool IsDark, Color Window, Color Surface, Color Text, Color MutedText, Color Border,
    Color Accent, Color OnAccent, Color Selection, Color Bar, Color Error, Color Navigation, Color OnNavigation);

/// <summary>Implemented by our own controls that paint themselves.</summary>
public interface IThemed
{
    void ApplyTheme(Palette palette);
}

/// <summary>
/// Gives all windows the same look. A control can ask for a special role with its Tag:
/// "primary" (main button), "muted" (small grey text), "error", "surface" or "navigation".
/// </summary>
public static class Theme
{
    private static readonly Palette Light = new(
        IsDark: false,
        Window: Rgb(0xF7F4EE), Surface: Rgb(0xFFFFFF), Text: Rgb(0x2B2620), MutedText: Rgb(0x6B6257),
        Border: Rgb(0xDED7CA), Accent: Rgb(0x9A5E05), OnAccent: Color.White, Selection: Rgb(0xF6E3C0),
        Bar: Rgb(0xB8720A), Error: Rgb(0xB3261E), Navigation: Rgb(0x2F271D), OnNavigation: Rgb(0xEFE7DA));

    private static readonly Palette Dark = new(
        IsDark: true,
        Window: Rgb(0x1B1814), Surface: Rgb(0x26221C), Text: Rgb(0xEFE9DF), MutedText: Rgb(0xB0A698),
        Border: Rgb(0x443D33), Accent: Rgb(0x9A5E05), OnAccent: Color.White, Selection: Rgb(0x57431F),
        Bar: Rgb(0xC98324), Error: Rgb(0xFF9C92), Navigation: Rgb(0x14110D), OnNavigation: Rgb(0xEFE7DA));

    public static Palette Current { get; private set; } = Light;

    public static void Use(bool dark) => Current = dark ? Dark : Light;

    /// <summary>Colours a control and everything inside it.</summary>
    public static void Apply(Control control)
    {
        if (control is IThemed themed)
            themed.ApplyTheme(Current);
        else
            ApplyStandardColours(control, Current);

        foreach (Control child in control.Controls)
            Apply(child);
    }

    private static void ApplyStandardColours(Control control, Palette palette)
    {
        switch (control)
        {
            case Form form:
                form.BackColor = palette.Window;
                form.ForeColor = palette.Text;
                SetTitleBar(form, palette.IsDark);
                break;
            case ButtonBase button and (Button or RadioButton { Appearance: Appearance.Button }):
                ApplyButton(button, palette);
                break;
            case TextBoxBase or ListControl or UpDownBase:
                control.BackColor = palette.Surface;
                control.ForeColor = palette.Text;
                break;
            case LinkLabel link:
                link.LinkColor = link.ActiveLinkColor = palette.Bar;
                break;
            case Label:
                control.ForeColor = control.Tag switch
                {
                    "muted" => palette.MutedText,
                    "error" => palette.Error,
                    "navigation" => palette.OnNavigation,
                    _ => palette.Text
                };
                break;
            default:
                control.BackColor = control.Tag switch
                {
                    "surface" => palette.Surface,
                    "navigation" => palette.Navigation,
                    _ => Color.Empty // Same as the parent.
                };
                control.ForeColor = palette.Text;
                break;
        }
    }

    private static void ApplyButton(ButtonBase button, Palette palette)
    {
        var (back, text) = button.Tag switch
        {
            "primary" => (palette.Accent, palette.OnAccent),
            "navigation" => (palette.Navigation, palette.OnNavigation),
            _ => (palette.Surface, palette.Text)
        };
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = back;
        button.ForeColor = text;
        button.FlatAppearance.BorderColor = button.Tag is null ? palette.Border : back;
        button.FlatAppearance.MouseOverBackColor = Mix(back, palette.Bar, 0.25);
        button.FlatAppearance.MouseDownBackColor = Mix(back, palette.Bar, 0.45);

        if (button is RadioButton)
            button.FlatAppearance.CheckedBackColor = button.Tag is "navigation" ? palette.Accent : palette.Selection;
    }

    private static Color Rgb(int value) => Color.FromArgb(255, Color.FromArgb(value));

    private static Color Mix(Color first, Color second, double share) => Color.FromArgb(
        (int)(first.R + (second.R - first.R) * share),
        (int)(first.G + (second.G - first.G) * share),
        (int)(first.B + (second.B - first.B) * share));

    /// <summary>Asks Windows for a dark title bar. Windows Forms has no property for this.</summary>
    private static void SetTitleBar(Form form, bool dark)
    {
        const int useImmersiveDarkMode = 20;
        var value = dark ? 1 : 0;
        _ = DwmSetWindowAttribute(form.Handle, useImmersiveDarkMode, ref value, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);
}
