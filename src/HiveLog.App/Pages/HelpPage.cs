using System.Diagnostics;
using HiveLog.App.Infrastructure;

namespace HiveLog.App.Pages;

/// <summary>Short instructions and information about the program.</summary>
public partial class HelpPage : PageBase
{
    private static readonly (string Heading, string Text)[] Sections =
    [
        ("What is HiveLog?",
            "A journal for beekeepers. It remembers when every hive was opened, how strong it was, how much honey " +
            "it gave and which medicine it received, and it tells you which hives need you next."),
        ("First steps",
            "1. Apiaries: add the place where your hives stand. \"Find coordinates\" looks up the town for the weather forecast.\n" +
            "2. Hives: add each hive with a short code, for example V-01.\n" +
            "3. Open journal: write down inspections, harvests and treatments of the selected hive."),
        ("Finding hives",
            "On the Hives page, type a part of the code, apiary, type or notes. You can combine this with the filters. " +
            "Click a column header to sort, and click it again to reverse the order."),
        ("When does a hive need attention?",
            "• The last inspection is more than 14 days ago (60 days from October to March).\n" +
            "• The last mite test found 3 or more mites per 100 bees and no treatment followed.\n" +
            "• The queen was not seen in the last 2 inspections, or she is 3 years old or older.\n" +
            "• The colony covers fewer than 4 frames during the season (April to September)."),
        ("Why can I not save my harvest?",
            "Many mite treatments have a waiting time. Honey taken during this time may contain medicine, " +
            "so HiveLog does not accept a harvest before the waiting time is over."),
        ("Keyboard",
            "Tab moves between fields, Enter opens the selected row or saves a window, Esc closes a window."),
        ("Your data",
            "Everything is stored only on this computer. For the weather forecast, the coordinates of the chosen apiary " +
            "are sent to Open-Meteo. The limits above are common rules of thumb and do not replace a veterinarian.")
    ];

    public HelpPage()
    {
        InitializeComponent();
        versionLabel.Text = $"HiveLog {Application.ProductVersion.Split('+')[0]}  |  Visual Programming project, " +
                            "International Balkan University  |  Lavdrim Saliu";
        using var headingFont = new Font("Segoe UI", 12F, FontStyle.Bold);
        foreach (var (heading, text) in Sections)
        {
            helpText.SelectionFont = headingFont;
            helpText.AppendText(heading + "\n");
            helpText.SelectionFont = helpText.Font;
            helpText.AppendText(text + "\n\n");
        }
        helpText.Select(0, 0);
    }

    private async void weatherLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => await RunActionAsync(() =>
    {
        Process.Start(new ProcessStartInfo("https://open-meteo.com/") { UseShellExecute = true });
        return Task.CompletedTask;
    });
}
