using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace tplay.Ui;

public static class AlbumArt
{
    private static readonly char[] Palette = { ' ', '░', '▒', '▓', '█' };

    public static string? Convert(byte[]? imageData, int width = 40, int height = 20)
    {
        if (imageData == null || imageData.Length == 0)
            return null;

        try
        {
            using var image = Image.Load<Rgba32>(imageData);
            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(width, height),
                Mode = ResizeMode.Stretch
            }));

            var result = new char[height, width];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var pixel = image[x, y];
                    var brightness = (pixel.R * 0.299f + pixel.G * 0.587f + pixel.B * 0.114f) / 255f;
                    var paletteIndex = (int)(brightness * (Palette.Length - 1));
                    result[y, x] = Palette[paletteIndex];
                }
            }

            return RenderGrid(result, width, height);
        }
        catch
        {
            return null;
        }
    }

    private static string RenderGrid(char[,] grid, int width, int height)
    {
        var lines = new string[height];
        for (int y = 0; y < height; y++)
        {
            var line = new char[width];
            for (int x = 0; x < width; x++)
            {
                line[x] = grid[y, x];
            }
            lines[y] = new string(line);
        }
        return string.Join("\n", lines);
    }
}