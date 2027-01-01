using ParcelJourney.Core.Flying;

namespace ParcelJourney.Tests;

public class FlyingTests
{
    private static readonly SkyThing[] CoinInTheMiddle = [SkyThing.Storm, SkyThing.Coin, SkyThing.Nothing];

    [Test]
    public void Pass_CoinAndStorm_CountsTheCoinsAndNeverGoesBelowZero()
    {
        var game = new FlyingGame([CoinInTheMiddle, CoinInTheMiddle, CoinInTheMiddle, CoinInTheMiddle]);

        game.Pass();
        var afterCoin = game.Coins;
        game.MoveTo(0);
        game.Pass();
        game.Pass();
        var afterStorms = game.Coins;
        game.MoveTo(2);
        var last = game.Pass();

        Assert.Multiple(() =>
        {
            Assert.That(afterCoin, Is.EqualTo(1));
            Assert.That(afterStorms, Is.Zero);
            Assert.That(last, Is.EqualTo(SkyThing.Nothing));
            Assert.That(game.IsFinished, Is.True);
            Assert.Throws<InvalidOperationException>(() => game.Pass());
        });
    }

    [TestCase(-1, 0)]
    [TestCase(3, 2)]
    public void MoveTo_OutsideTheSky_StaysInside(int height, int expected)
    {
        var game = new FlyingGame([CoinInTheMiddle]);

        game.MoveTo(height);

        Assert.That(game.Height, Is.EqualTo(expected));
    }

    [Test]
    public void PickRandom_EveryWaveHasAStormAndAFreeHeight([Range(1, 20)] int seed)
    {
        var waves = SkyCatalog.PickRandom(new Random(seed));

        Assert.Multiple(() =>
        {
            Assert.That(waves, Has.Count.EqualTo(SkyCatalog.WaveCount));
            Assert.That(waves.Select(wave => wave.Count(thing => thing == SkyThing.Storm)), Is.All.InRange(1, SkyCatalog.HeightCount - 1));
            Assert.That(waves.Count(wave => wave.Contains(SkyThing.Coin)), Is.EqualTo(8));
        });
    }
}
