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

        using var player = new AudioPlayer();
        var layout = new PlayerLayout();

        queue.SetCurrentIndex(0);

        var keyboard = new KeyboardHandler();
        var isRunning = true;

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
            isRunning = false;
            keyboard.Stop();
            player.Stop();
        };

        player.PlaybackEnded += () =>
        {
            var next = queue.Next();
            if (next != null)
                player.Load(next.FilePath);
        };

        var current = queue.Current;
        if (current != null)
            player.Load(current.FilePath);

        keyboard.Start();
        player.Play();

        var amplitudeHistory = new float[32];
        var historyIndex = 0;

        while (isRunning)
        {
            var track = queue.Current;
            if (track == null) break;

            var albumArt = AlbumArt.Convert(track.AlbumArt);
            var currentTime = TimeSpan.FromMilliseconds(player.Time);
            var progressBar = ProgressBar.Draw(currentTime, track.Duration);

            var repeatMode = queue.RepeatMode.ToString();
            var controls = Controls.Draw(
                player.IsPlaying,
                queue.ShuffleEnabled,
                repeatMode,
                player.Volume);

            float[] amplitudes = GenerateVisualization(player, track.Duration);
            var visualizer = Visualizer.DrawSimple(amplitudes);

            layout.Render(
                albumArt,
                track.Title,
                track.Artist,
                track.Album,
                track.Year,
                progressBar,
                currentTime,
                track.Duration,
                controls,
                visualizer,
                queue.Tracks.Select(t => t.DisplayName));

            await Task.Delay(50);
        }

        Console.WriteLine("Exiting tplay...");
    }

    private static float[] GenerateVisualization(AudioPlayer player, TimeSpan duration)
    {
        var amplitudes = new float[32];
        
        if (!player.IsPlaying || duration.TotalSeconds <= 0)
        {
            return amplitudes;
        }

        var seed = player.Time / 100;
        var random = new Random((int)seed);
        
        for (int i = 0; i < amplitudes.Length; i++)
        {
            var baseAmp = Math.Sin(seed * 0.3 + i * 0.4) * 0.25 + 0.35;
            var variation = random.NextDouble() * 0.4;
            var beat = (i % 4 == 0) ? 0.2 : 0;
            amplitudes[i] = (float)(baseAmp + variation + beat);
            amplitudes[i] = Math.Clamp(amplitudes[i], 0.1f, 1f);
        }

        return amplitudes;
    }
}