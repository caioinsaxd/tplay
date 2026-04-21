using LibVLCSharp.Shared;

namespace tplay.Audio;

public class AudioPlayer : IDisposable
{
    private readonly LibVLC _libVLC;
    private MediaPlayer? _mediaPlayer;
    private Media? _currentMedia;
    private bool _disposed;

    public event Action? PlaybackEnded;
    public event Action<long, long>? PositionChanged;

    public bool IsPlaying => _mediaPlayer?.IsPlaying ?? false;
    public bool IsPaused => _mediaPlayer?.State == VLCState.Paused;

    public long Length => _mediaPlayer?.Length ?? 0;
    public long Time => _mediaPlayer?.Time ?? 0;
    
    public long Rate => _mediaPlayer != null ? (long)(_mediaPlayer.Position * 1000) : 0;

    public int Volume
    {
        get => _mediaPlayer?.Volume ?? 0;
        set
        {
            if (_mediaPlayer != null)
                _mediaPlayer.Volume = value;
        }
    }

    public AudioPlayer()
    {
        Core.Initialize();
        _libVLC = new LibVLC("--no-video", "--quiet");
        _mediaPlayer = new MediaPlayer(_libVLC);

        _mediaPlayer.EndReached += OnEndReached;
        _mediaPlayer.PositionChanged += OnPositionChanged;
    }

    public bool Load(string filePath)
    {
        try
        {
            _currentMedia?.Dispose();
            _currentMedia = new Media(_libVLC, filePath, FromType.FromPath);

            _mediaPlayer!.Play(_currentMedia);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void Play()
    {
        _mediaPlayer?.Play();
    }

    public void Pause()
    {
        if (_mediaPlayer?.IsPlaying == true)
            _mediaPlayer.Pause();
    }

    public void Stop()
    {
        _mediaPlayer?.Stop();
    }

    public void Seek(long milliseconds)
    {
        if (_mediaPlayer != null)
            _mediaPlayer.Time = milliseconds;
    }

    public void SeekForward(int milliseconds = 5000)
    {
        var newTime = Math.Min(Time + milliseconds, Length);
        Seek(newTime);
    }

    public void SeekBackward(int milliseconds = 5000)
    {
        var newTime = Math.Max(Time - milliseconds, 0);
        Seek(newTime);
    }

    private void OnEndReached(object? sender, EventArgs e)
    {
        PlaybackEnded?.Invoke();
    }

    private void OnPositionChanged(object? sender, MediaPlayerPositionChangedEventArgs e)
    {
        PositionChanged?.Invoke(Time, Length);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _mediaPlayer?.Stop();
        _currentMedia?.Dispose();
        _mediaPlayer?.Dispose();
        _libVLC.Dispose();
    }
}