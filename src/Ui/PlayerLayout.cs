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
        AnsiConsole.Clear();

        AnsiConsole.Write(new Rule("[bold cyan]tplay[/]").RuleStyle(Style.Parse("cyan")).Justify(Justify.Center));

        var queueLines = queue.Take(8).ToList();

        var grid = new Grid();
        grid.AddColumn();
        grid.AddRow(new Text(""));
        grid.AddRow(new Markup($"[bold cyan]{trackTitle}[/]"));
        grid.AddRow(new Markup($"[dim]{artist} — {album} ({year})[/]"));
        grid.AddRow(new Markup(progressBar));
        grid.AddRow(new Markup($"  [white]{currentTime:mm\\:ss} / {totalTime:mm\\:ss}[/]"));
        grid.AddRow(new Markup(controls));
        foreach (var line in visualizer.Split('\n').Where(l => !string.IsNullOrEmpty(l)))
        {
            grid.AddRow(new Markup(line));
        }

        var albumArtPanel = string.IsNullOrEmpty(albumArt) 
            ? null 
            : new Panel(new Text(albumArt)).Border(BoxBorder.Double).BorderColor(Color.Yellow);

        var rows = new List<IRenderable>();
        if (albumArtPanel != null)
            rows.Add(albumArtPanel);
        rows.Add(new Panel(grid).Border(BoxBorder.Rounded).BorderColor(Color.Cyan));

        var queueContent = string.Join("\n", queueLines.Select((t, i) => 
            i == 0 ? $"[cyan]▸[/] {t} [dim](tocando)[/]" : $"  {t}"));

        var queuePanel = new Panel(new Markup(queueContent))
            .Header("[bold]FILA[/]")
            .Border(BoxBorder.Rounded);

        rows.Add(queuePanel);

        var mainPanel = new Panel(new Rows(rows))
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Cyan);

        AnsiConsole.Write(mainPanel);
    }
}