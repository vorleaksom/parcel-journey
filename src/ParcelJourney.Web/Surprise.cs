using ParcelJourney.Core.Surprises;

namespace ParcelJourney.Web;

// The surprise box of one journey
public class Surprise
{
    private readonly TaskCompletionSource _opened = new();

    public Surprise(Sticker sticker, int coins)
    {
        Sticker = sticker;
        Coins = coins;
    }

    public Sticker Sticker { get; }

    public int Coins { get; }

    public bool IsNew { get; private set; }

    public bool IsOpen
    {
        get { return _opened.Task.IsCompleted; }
    }

    // The cat waits for this, or until the time is over
    public Task Opened
    {
        get { return _opened.Task; }
    }

    public void Open(bool isNew)
    {
        IsNew = isNew;
        _opened.TrySetResult();
    }
}
