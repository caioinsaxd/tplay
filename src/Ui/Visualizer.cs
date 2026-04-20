namespace tplay.Ui;

public static class Visualizer
{
    private static readonly char[] Bars = { '▁', '▂', '▃', '▄', '▅', '▆', '▇', '█' };

    public static string Draw(IReadOnlyList<float> amplitudes, int width = 40, int height = 8)
    {
        if (amplitudes.Count == 0)
            return string.Empty;

        var barCount = Math.Min(amplitudes.Count, width);
        var result = new List<string>();

        for (int row = height - 1; row >= 0; row--)
        {
            var line = new char[barCount];
            for (int i = 0; i < barCount; i++)
            {
                var amplitude = amplitudes[i];
                var threshold = (float)row / height;
                line[i] = amplitude >= threshold ? Bars[height - 1 - row] : ' ';
            }
            result.Add(new string(line));
        }

        return string.Join("\n", result);
    }

    public static string DrawSimple(IReadOnlyList<float> amplitudes, int width = 30)
    {
        if (amplitudes.Count == 0)
            return new string('-', width);

        var barCount = Math.Min(amplitudes.Count, width);
        var result = new char[width];

        for (int i = 0; i < width; i++)
        {
            var ampIndex = (int)((float)i / width * barCount);
            var amp = ampIndex < amplitudes.Count ? amplitudes[ampIndex] : 0;
            var barIndex = (int)(amp * 7);
            result[i] = Bars[Math.Min(barIndex, 7)];
        }

        return new string(result);
    }
}