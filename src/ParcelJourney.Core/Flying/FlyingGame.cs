namespace ParcelJourney.Core.Flying;

public class FlyingGame
{
    private readonly IReadOnlyList<IReadOnlyList<SkyThing>> _waves;

    public FlyingGame(IReadOnlyList<IReadOnlyList<SkyThing>> waves)
    {
        _waves = waves;
    }

    public IReadOnlyList<IReadOnlyList<SkyThing>> Waves
    {
        get { return _waves; }
    }

    // 0 is the highest, and the plane starts in the middle
    public int Height { get; private set; } = 1;

    public int PassedCount { get; private set; }

    public int Coins { get; private set; }

    public bool IsFinished
    {
        get { return PassedCount >= _waves.Count; }
    }

    public void MoveTo(int height)
    {
        Height = Math.Clamp(height, 0, SkyCatalog.HeightCount - 1);
    }

    // Runs when the next wave reaches the plane. A storm blows one coin away
    public SkyThing Pass()
    {
        if (IsFinished)
        {
            throw new InvalidOperationException("The plane already passed everything.");
        }

        var thing = _waves[PassedCount][Height];
        PassedCount++;

        if (thing == SkyThing.Coin)
        {
            Coins++;
        }
        else if (thing == SkyThing.Storm)
        {
            Coins = Math.Max(Coins - 1, 0);
        }

        return thing;
    }
}
