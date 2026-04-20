using Spectre.Console;
using Spectre.Console.Rendering;

namespace tplay.Ui;

public class PlayerLayout
{
    public void Render(
        string? albumArt,
        string trackTitle,
        string artist,
        string album,
        int year,
        string progressBar,
        TimeSpan currentTime,
        TimeSpan totalTime,
        string controls,
        string visualizer,
        IEnumerable<string> queue)
    {
        if (!Console.IsOutputRedirected)
        {
            try { AnsiConsole.Clear(); } catch { }
        }

        if (!Console.IsOutputRedirected)
        {
            RenderAnsi(trackTitle, artist, album, year, progressBar, currentTime, totalTime, controls, visualizer, queue, albumArt);
        }
        else
        {
            RenderPlain(trackTitle, artist, album, year, progressBar, currentTime, totalTime, controls, visualizer, queue);
        }
    }

    private void RenderAnsi(string trackTitle, string artist, string album, int year, string progressBar,
        TimeSpan currentTime, TimeSpan totalTime, string controls, string visualizer,
        IEnumerable<string> queue, string? albumArt)
    {
        AnsiConsole.Write(new Rule("[bold cyan]tplay[/]").RuleStyle(Style.Parse("cyan")).Justify(Justify.Center));

        var queueLines = queue.Take(8).ToList();

        var grid = new Grid();
        grid.AddColumn();
        grid.AddRow(new Text(""));
        grid.AddRow(new Markup($"[bold cyan]{trackTitle}[/]"));
        grid.AddRow(new Markup($"[dim]{artist} — {album} ({year})[/]"));
        grid.AddRow(new Text(progressBar));
        grid.AddRow(new Markup("  [white]" + currentTime.ToString(@"mm\:ss") + " / " + totalTime.ToString(@"mm\:ss") + "[/]"));
        grid.AddRow(new Text(controls));
        foreach (var line in visualizer.Split('\n').Where(l => !string.IsNullOrEmpty(l)))
        {
            grid.AddRow(new Text(line));
        }

        var albumArtPanel = string.IsNullOrEmpty(albumArt) 
            ? null 
            : new Panel(new Text(albumArt)).Border(BoxBorder.Double).BorderColor(Color.Yellow);

        var rows = new List<IRenderable>();
        if (albumArtPanel != null)
            rows.Add(albumArtPanel);
        rows.Add(new Panel(grid).Border(BoxBorder.Rounded).BorderColor(Color.Cyan));

        var queueContent = string.Join("\n", queueLines.Select((t, i) => 
            i == 0 ? "[cyan]▸[/] " + t + " [dim](tocando)[/]" : "  " + t));

        var queuePanel = new Panel(new Markup(queueContent))
            .Header("[bold]FILA[/]")
            .Border(BoxBorder.Rounded);

        rows.Add(queuePanel);

        var mainPanel = new Panel(new Rows(rows))
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Cyan);

        AnsiConsole.Write(mainPanel);
    }

    private void RenderPlain(string trackTitle, string artist, string album, int year, string progressBar,
        TimeSpan currentTime, TimeSpan totalTime, string controls, string visualizer, IEnumerable<string> queue)
    {
        var lines = new List<string>
        {
            "╔══════════════════════════════════════════════════════════╗",
            "║  tplay                                            ║",
            "╠══════════════════════════════════════════════════════════╣",
            "║  " + Truncate(trackTitle, 48) + " ║",
            "║  " + Truncate(artist + " — " + album + " (" + year + ")", 48) + " ║",
            "║  " + Truncate(progressBar, 48) + " ║",
            "║  " + Truncate(currentTime.ToString(@"mm\:ss") + " / " + totalTime.ToString(@"mm\:ss"), 48) + " ║",
            "║  " + Truncate(controls, 48) + " ║"
        };

        foreach (var line in visualizer.Split('\n').Where(l => !string.IsNullOrEmpty(l)))
        {
            lines.Add("║  " + Truncate(line, 48) + " ║");
        }

        lines.Add("╠══════════════════════════════════════════════════════════╣");
        lines.Add("║  FILA:                                             ║");

        foreach (var (t, i) in queue.Take(8).Select((t, i) => (t, i)))
        {
            var marker = i == 0 ? "▸" : " ";
            lines.Add("║    " + marker + " " + Truncate(t, 42) + " ║");
        }

        lines.Add("╚══════════════════════════════════════════════════════════╝");

        foreach (var line in lines)
            Console.WriteLine(line);
    }

    private static string Truncate(string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            return value.PadRight(maxLength);
        return value[..(maxLength - 3)] + "...";
    }
}