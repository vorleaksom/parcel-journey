using ParcelJourney.Core.Boxes;
using ParcelJourney.Core.Destinations;
using ParcelJourney.Core.Sorting;

namespace ParcelJourney.Tests;

public class BoxTests
{
    private static readonly BoxParcel Kyoto = new("Kyoto", SortingCatalog.Japan, 6);
    private static readonly BoxParcel Osaka = new("Osaka", SortingCatalog.Japan, 5);
    private static readonly BoxParcel Sapporo = new("Sapporo", SortingCatalog.Japan, 4);
    private static readonly BoxParcel Lyon = new("Lyon", SortingCatalog.France, 2);

    [Test]
    public void Pack_WrongCountryOrTooHeavy_KeepsTheParcelOutOfTheBox()
    {
        var box = new ShippingBox(SortingCatalog.Japan);
        var game = new BoxGame([Kyoto, Osaka, Sapporo, Lyon], [box]);

        game.Pack(Kyoto, box);

        Assert.Multiple(() =>
        {
            Assert.That(game.Pack(Lyon, box), Is.EqualTo(BoxResult.WrongCountry));
            Assert.That(game.Pack(Osaka, box), Is.EqualTo(BoxResult.TooHeavy));
            // Exactly the maximum weight still fits
            Assert.That(game.Pack(Sapporo, box), Is.EqualTo(BoxResult.Packed));
            Assert.That(box.Parcels, Is.EqualTo(new[] { Kyoto, Sapporo }));
            Assert.That(game.IsFinished, Is.False);
        });
    }

    [Test]
    public void Score_CountsOnlyPackedParcelsThatWereNeverRefused()
    {
        var japan = new ShippingBox(SortingCatalog.Japan);
        var france = new ShippingBox(SortingCatalog.France);
        var game = new BoxGame([Kyoto, Lyon], [japan, france]);

        game.Pack(Lyon, japan);
        game.Pack(Lyon, france);
        game.Pack(Kyoto, japan);
        var whenFull = game.Score;
        game.TakeOut(Kyoto);
        var afterTakingOut = game.Score;
        game.Pack(Kyoto, japan);

        Assert.Multiple(() =>
        {
            Assert.That(whenFull, Is.EqualTo(1));
            Assert.That(afterTakingOut, Is.Zero);
            Assert.That(game.Score, Is.EqualTo(1));
            Assert.That(game.IsFinished, Is.True);
        });
    }

    // A fast double tap must not pack the parcel twice
    [Test]
    public void Pack_WhenTheParcelIsAlreadyInABox_Throws()
    {
        var box = new ShippingBox(SortingCatalog.Japan);
        var game = new BoxGame([Sapporo], [box]);
        game.Pack(Sapporo, box);

        Assert.Multiple(() =>
        {
            Assert.Throws<InvalidOperationException>(() => game.Pack(Sapporo, box));
            Assert.That(box.Weight, Is.EqualTo(Sapporo.Weight));
        });
    }

    [Test]
    public void CreateGame_HasYourParcelAndCanBeSolved([Range(1, 60)] int seed)
    {
        var destination = DestinationCatalog.All[seed % DestinationCatalog.All.Count];
        var game = BoxCatalog.CreateGame(new Random(seed), destination);

        Assert.Multiple(() =>
        {
            Assert.That(game.Parcels, Has.Count.EqualTo(BoxCatalog.ParcelCount));
            Assert.That(game.Parcels.Select(parcel => parcel.City), Is.Unique);
            Assert.That(game.Parcels.Single(parcel => parcel.IsYours).City, Is.EqualTo(destination.City));
            Assert.That(CanFinish(game), Is.True);
        });
    }

    // Tries every box for every parcel
    private static bool CanFinish(BoxGame game)
    {
        var parcel = game.Parcels.FirstOrDefault(parcel => !game.IsPacked(parcel));
        if (parcel == null)
        {
            return true;
        }

        foreach (var box in game.Boxes)
        {
            if (game.Pack(parcel, box) != BoxResult.Packed)
            {
                continue;
            }

            if (CanFinish(game))
            {
                return true;
            }

            game.TakeOut(parcel);
        }

        return false;
    }
}
