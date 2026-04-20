namespace tplay.Ui;

public static class Controls
{
    private const string PrevBtn = "[|<]";
    private const string RewindBtn = "[<<]";
    private const string PlayBtn = "[ || ]";
    private const string ForwardBtn = "[>>]";
    private const string NextBtn = "[>|]";
    private const string ShuffleOff = "[S]";
    private const string ShuffleOn = "[S]*";
    private const string RepeatOff = "[R]";
    private const string RepeatAll = "[R]*";
    private const string RepeatOne = "[R]1";

    public static string Draw(
        bool isPlaying,
        bool shuffleEnabled,
        string repeatMode,
        int volume)
    {
        var playPause = isPlaying ? "[ ⏸ ]" : "[ ▶ ]";

        var shuffle = shuffleEnabled ? ShuffleOn : ShuffleOff;
        var repeat = repeatMode switch
        {
            "All" => RepeatAll,
            "One" => RepeatOne,
            _ => RepeatOff
        };

        var volumeBar = VolumeBar.Draw(volume / 100f, 10);

        return $"{PrevBtn}  {RewindBtn}  {playPause}  {ForwardBtn}  {NextBtn}    {shuffle} {repeat}    VOL {volumeBar}";
    }

    public static string DrawSimple()
    {
        return $"{PrevBtn}  {RewindBtn}  {PlayBtn}  {ForwardBtn}  {NextBtn}";
    }
}

public static class VolumeBar
{
    private const char Filled = '=';
    private const char Empty = '-';

    public static string Draw(float volume, int width = 10)
    {
        volume = Math.Clamp(volume, 0, 1);
        var filled = (int)(volume * width);
        var empty = width - filled;

        return $"[{new string(Filled, filled)}{new string(Empty, empty)}]";
    }
}