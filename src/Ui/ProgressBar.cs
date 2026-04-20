namespace tplay.Ui;

public static class ProgressBar
{
    private const char Filled = '▶';
    private const char Empty = '-';

    public static string Draw(TimeSpan current, TimeSpan total, int width = 30)
    {
        if (total.TotalSeconds <= 0)
            return $"[{new string(Empty, width)}]";

        var progress = current.TotalSeconds / total.TotalSeconds;
        var filled = (int)(progress * width);
        var empty = width - filled;

        var filledStr = new string(Filled, Math.Min(filled, width));
        var emptyStr = new string(Empty, Math.Max(empty, 0));

        return $"[{filledStr}{emptyStr}]";
    }

    public static string Draw(double progress, int width = 30)
    {
        progress = Math.Clamp(progress, 0, 1);
        var filled = (int)(progress * width);
        var empty = width - filled;

        return $"[{new string(Filled, filled)}{new string(Empty, empty)}]";
    }
}