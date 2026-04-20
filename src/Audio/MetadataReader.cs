using TagLib;
using tplay.Models;

namespace tplay.Audio;

public static class MetadataReader
{
    private static readonly string[] SupportedExtensions = { ".mp3", ".flac", ".ogg", ".wav", ".m4a", ".aac" };

    public static bool IsSupported(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        return SupportedExtensions.Contains(extension);
    }

    public static Track? Read(string filePath)
    {
        try
        {
            using var file = TagLib.File.Create(filePath);
            
            var track = new Track
            {
                FilePath = filePath,
                Title = file.Tag.Title ?? string.Empty,
                Artist = file.Tag.FirstPerformer ?? "Unknown Artist",
                Album = file.Tag.Album ?? "Unknown Album",
                Year = (int)file.Tag.Year,
                Duration = file.Properties.Duration,
                AlbumArt = file.Tag.Pictures.Length > 0 
                    ? file.Tag.Pictures[0].Data.Data 
                    : null
            };

            return track;
        }
        catch
        {
            return new Track
            {
                FilePath = filePath,
                Title = Path.GetFileNameWithoutExtension(filePath),
                Artist = "Unknown Artist",
                Album = "Unknown Album",
                Year = 0,
                Duration = TimeSpan.Zero
            };
        }
    }

    public static IEnumerable<Track> ReadDirectory(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
            return Enumerable.Empty<Track>();

        var tracks = Directory.GetFiles(directoryPath)
            .Where(IsSupported)
            .Select(Read)
            .Where(t => t != null)
            .Cast<Track>()
            .OrderBy(t => t.Title)
            .ToList();

        return tracks;
    }
}