using tplay.Audio;
using tplay.Input;
using tplay.Models;
using tplay.Ui;

namespace tplay;

class Program
{
    static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: tplay <music-directory>");
            return;
        }

        var directory = args[0];
        if (!Directory.Exists(directory))
        {
            Console.WriteLine($"Directory not found: {directory}");
            return;
        }

        var queue = new Queue();
        var tracks = MetadataReader.ReadDirectory(directory);
        queue.AddRange(tracks);

        if (queue.Tracks.Count == 0)
        {
            Console.WriteLine("No supported audio files found.");
            return;
        }

        var player = new AudioPlayer();
        var analyzer = new AudioAnalyzer();
        var layout = new PlayerLayout();

        queue.SetCurrentIndex(0);

        var keyboard = new KeyboardHandler();
        keyboard.OnPlayPause += () =>
        {
            if (player.IsPlaying)
                player.Pause();
            else
                player.Play();
        };
        keyboard.OnNext += () =>
        {
            var next = queue.Next();
            if (next != null)
                player.Load(next.FilePath);
        };
        keyboard.OnPrevious += () =>
        {
            var prev = queue.Previous();
            if (prev != null)
                player.Load(prev.FilePath);
        };
        keyboard.OnSeekForward += () => player.SeekForward();
        keyboard.OnSeekBackward += () => player.SeekBackward();
        keyboard.OnVolumeUp += () => player.Volume = Math.Min(100, player.Volume + 5);
        keyboard.OnVolumeDown += () => player.Volume = Math.Max(0, player.Volume - 5);
        keyboard.OnToggleShuffle += () => queue.ToggleShuffle();
        keyboard.OnToggleRepeat += () => queue.ToggleRepeat();
        keyboard.OnQuit += () =>
        {
            keyboard.Stop();
            player.Dispose();
            Environment.Exit(0);
        };

        player.PlaybackEnded += () =>
        {
            var next = queue.Next();
            if (next != null)
                player.Load(next.FilePath);
            else
                player.Stop();
        };

        var current = queue.Current;
        if (current != null)
            player.Load(current.FilePath);

        keyboard.Start();

        while (true)
        {
            var track = queue.Current;
            if (track == null) break;

            var albumArt = AlbumArt.Convert(track.AlbumArt);
            var progressBar = ProgressBar.Draw(
                TimeSpan.FromMilliseconds(player.Time),
                track.Duration);

            var repeatMode = queue.RepeatMode.ToString();
            var controls = Controls.Draw(
                player.IsPlaying,
                queue.ShuffleEnabled,
                repeatMode,
                player.Volume);

            layout.Render(
                albumArt,
                track.Title,
                track.Artist,
                track.Album,
                track.Year,
                progressBar,
                TimeSpan.FromMilliseconds(player.Time),
                track.Duration,
                controls,
                string.Empty,
                queue.Tracks.Select(t => t.DisplayName));

            await Task.Delay(100);
        }

        player.Dispose();
        keyboard.Stop();
    }
}