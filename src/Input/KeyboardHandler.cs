using Console = System.Console;

namespace tplay.Input;

public class KeyboardHandler
{
    private readonly Dictionary<ConsoleKey, Action> _handlers = new();
    private bool _isRunning;

    public event Action? OnPlayPause;
    public event Action? OnNext;
    public event Action? OnPrevious;
    public event Action? OnSeekForward;
    public event Action? OnSeekBackward;
    public event Action? OnVolumeUp;
    public event Action? OnVolumeDown;
    public event Action? OnToggleShuffle;
    public event Action? OnToggleRepeat;
    public event Action? OnQuit;

    public void Start()
    {
        _isRunning = true;
        var thread = new Thread(ReadKeys);
        thread.IsBackground = true;
        thread.Start();
    }

    public void Stop()
    {
        _isRunning = false;
    }

    private void ReadKeys()
    {
        while (_isRunning)
        {
            if (!Console.IsInputRedirected && Console.KeyAvailable)
            {
                var key = Console.ReadKey(intercept: true).Key;
                HandleKey(key);
            }
            else
            {
                Thread.Sleep(50);
            }
        }
    }

    private void HandleKey(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.Spacebar:
                OnPlayPause?.Invoke();
                break;
            case ConsoleKey.RightArrow:
                OnSeekForward?.Invoke();
                break;
            case ConsoleKey.LeftArrow:
                OnSeekBackward?.Invoke();
                break;
            case ConsoleKey.N:
                OnNext?.Invoke();
                break;
            case ConsoleKey.P:
                OnPrevious?.Invoke();
                break;
            case ConsoleKey.Add:
            case ConsoleKey.OemPlus:
                OnVolumeUp?.Invoke();
                break;
            case ConsoleKey.Subtract:
            case ConsoleKey.OemMinus:
                OnVolumeDown?.Invoke();
                break;
            case ConsoleKey.S:
                OnToggleShuffle?.Invoke();
                break;
            case ConsoleKey.R:
                OnToggleRepeat?.Invoke();
                break;
            case ConsoleKey.Q:
                OnQuit?.Invoke();
                break;
        }
    }
}