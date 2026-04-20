namespace tplay.Models;

public class Queue
{
    private readonly List<Track> _tracks = new();
    private int _currentIndex = -1;
    private readonly Random _random = new();
    private bool _shuffleEnabled;
    private RepeatMode _repeatMode = RepeatMode.None;

    public int CurrentIndex => _currentIndex;
    public bool ShuffleEnabled => _shuffleEnabled;
    public RepeatMode RepeatMode => _repeatMode;

    public Track? Current => _currentIndex >= 0 && _currentIndex < _tracks.Count 
        ? _tracks[_currentIndex] 
        : null;

    public IReadOnlyList<Track> Tracks => _tracks.AsReadOnly();

    public void Add(Track track) => _tracks.Add(track);

    public void AddRange(IEnumerable<Track> tracks) => _tracks.AddRange(tracks);

    public void Clear() => _tracks.Clear();

    public Track? Next()
    {
        if (_tracks.Count == 0) return null;

        if (_shuffleEnabled)
        {
            if (_tracks.Count == 1) return Current;
            var nextIndex = _random.Next(_tracks.Count);
            while (nextIndex == _currentIndex && _tracks.Count > 1)
            {
                nextIndex = _random.Next(_tracks.Count);
            }
            _currentIndex = nextIndex;
            return Current;
        }

        if (_currentIndex < _tracks.Count - 1)
        {
            _currentIndex++;
            return Current;
        }

        if (_repeatMode == RepeatMode.All)
        {
            _currentIndex = 0;
            return Current;
        }

        return null;
    }

    public Track? Previous()
    {
        if (_tracks.Count == 0) return null;

        if (_currentIndex > 0)
        {
            _currentIndex--;
            return Current;
        }

        if (_repeatMode == RepeatMode.All)
        {
            _currentIndex = _tracks.Count - 1;
            return Current;
        }

        return Current;
    }

    public void SetCurrentIndex(int index)
    {
        if (index >= 0 && index < _tracks.Count)
        {
            _currentIndex = index;
        }
    }

    public void ToggleShuffle() => _shuffleEnabled = !_shuffleEnabled;

    public void ToggleRepeat()
    {
        _repeatMode = _repeatMode switch
        {
            RepeatMode.None => RepeatMode.All,
            RepeatMode.All => RepeatMode.One,
            RepeatMode.One => RepeatMode.None,
            _ => RepeatMode.None
        };
    }
}

public enum RepeatMode
{
    None,
    All,
    One
}