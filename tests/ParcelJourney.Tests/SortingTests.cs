using ParcelJourney.Core;
using ParcelJourney.Core.Destinations;
using ParcelJourney.Core.Sorting;

namespace ParcelJourney.Tests;

public class SortingTests
{
    [Test]
    public void Game_CountsOnlyTheParcelsInTheRightCountry()
    {
        var game = new SortingGame(
        [
            new SortingParcel("Kyoto", SortingCatalog.Japan),
            new SortingParcel("Lyon", SortingCatalog.France),
            new SortingParcel("Perth", SortingCatalog.Australia)
        ]);

        game.Sort(SortingCatalog.Japan);
        game.MoveNext();
        game.Sort(SortingCatalog.Australia);
        game.MoveNext();
        game.Miss();
        game.MoveNext();

        Assert.Multiple(() =>
        {
            Assert.That(game.IsFinished, Is.True);
            Assert.That(game.Score, Is.EqualTo(1));
        });
    }

    // A fast double tap must not count twice
    [Test]
    public void Sort_WhenTheParcelAlreadyLeftTheBelt_ThrowsAndKeepsTheScore()
    {
        var game = new SortingGame([new SortingParcel("Kyoto", SortingCatalog.Japan)]);
        game.Sort(SortingCatalog.Japan);

        Assert.Multiple(() =>
        {
            Assert.Throws<InvalidOperationException>(() => game.Sort(SortingCatalog.Japan));
            Assert.Throws<InvalidOperationException>(game.Miss);
            Assert.That(game.Score, Is.EqualTo(1));
        });
    }

    [Test]
    public void PickRandom_GivesDifferentParcelsAndEndsWithYours([Range(1, 20)] int seed)
    {
        var destination = DestinationCatalog.All[seed % DestinationCatalog.All.Count];
        var parcels = SortingCatalog.PickRandom(new Random(seed), destination);

        Assert.Multiple(() =>
        {
            Assert.That(parcels, Has.Count.EqualTo(SortingCatalog.ParcelCount));
            Assert.That(parcels.Select(parcel => parcel.City), Is.Unique);
            Assert.That(parcels.Count(parcel => parcel.IsYours), Is.EqualTo(1));
            Assert.That(parcels[^1].City, Is.EqualTo(destination.City));
        });
    }
}
