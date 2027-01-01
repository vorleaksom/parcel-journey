namespace ParcelJourney.Core.Flying;

// A wave has one thing for each height: high, middle and low
public static class SkyCatalog
{
    public const int HeightCount = 3;
    public const int WaveCount = 12;

    private const int EasyWaves = 4;

    public static IReadOnlyList<IReadOnlyList<SkyThing>> PickRandom(Random random)
    {
        return Enumerable.Range(0, WaveCount).Select(number => CreateWave(random, number)).ToList();
    }

    // At least one height is always free
    private static IReadOnlyList<SkyThing> CreateWave(Random random, int number)
    {
        var hasCoin = number % 3 != 2;
        var hasTwoStorms = number >= EasyWaves && random.Next(2) == 0;
        SkyThing[] wave =
        [
            SkyThing.Storm,
            hasTwoStorms ? SkyThing.Storm : SkyThing.Nothing,
            hasCoin ? SkyThing.Coin : SkyThing.Nothing
        ];
        random.Shuffle(wave);

        return wave;
    }
}
