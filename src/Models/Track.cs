namespace tplay.Models;

public class Track
{
    public required string FilePath { get; init; }
    public required string Title { get; set; }
    public required string Artist { get; set; }
    public required string Album { get; set; }
    public required int Year { get; set; }
    public required TimeSpan Duration { get; set; }
    public byte[]? AlbumArt { get; set; }

    public string DisplayName => string.IsNullOrWhiteSpace(Title) 
        ? Path.GetFileNameWithoutExtension(FilePath) 
        : $"{Artist} — {Title}";
}
