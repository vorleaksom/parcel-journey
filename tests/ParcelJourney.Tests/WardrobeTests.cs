using ParcelJourney.Core;
using ParcelJourney.Core.Shop;

namespace ParcelJourney.Tests;

public class WardrobeTests
{
    [Test]
    public void AddReward_GivesCoinsForStarsAndGames()
    {
        var wardrobe = new Wardrobe(2, [], []);
        var journey = new Journey(new Parcel("book", DeliveryService.Standard), []);

        while (journey.Status != JourneyStatus.Delivered)
        {
            journey.MoveNext();
        }

        var reward = wardrobe.AddReward(journey, 6);

        Assert.Multiple(() =>
        {
            Assert.That(reward, Is.EqualTo(21));
            Assert.That(wardrobe.Coins, Is.EqualTo(23));
        });
    }

    [Test]
    public void Buy_TakesTheCoinsAndReplacesTheItemInTheSamePlace()
    {
        var wardrobe = new Wardrobe(185, [], []);

        wardrobe.Buy(ShopCatalog.BowTie);
        wardrobe.Buy(ShopCatalog.Krama);

        Assert.Multiple(() =>
        {
            Assert.That(wardrobe.Coins, Is.EqualTo(5));
            Assert.That(wardrobe.Owns(ShopCatalog.BowTie), Is.True);
            Assert.That(wardrobe.GetUsed(ShopPlace.Neck), Is.EqualTo(ShopCatalog.Krama));
        });
    }

    [Test]
    public void Buy_WithoutEnoughCoinsOrTwice_ThrowsAndKeepsTheCoins()
    {
        var wardrobe = new Wardrobe(499, [ShopCatalog.BowTie.Name], []);

        Assert.Multiple(() =>
        {
            Assert.Throws<InvalidOperationException>(() => wardrobe.Buy(ShopCatalog.Crown));
            Assert.Throws<InvalidOperationException>(() => wardrobe.Buy(ShopCatalog.BowTie));
            Assert.That(wardrobe.Coins, Is.EqualTo(499));
        });
    }

    // A new player has no saved data yet
    [Test]
    public void Use_FreeItemWithoutCoins_WorksAndStaysAfterSaving()
    {
        var wardrobe = new Wardrobe(0, [], []);

        wardrobe.Use(ShopCatalog.BlueCap);
        var saved = new Wardrobe(wardrobe.Coins, wardrobe.OwnedNames, wardrobe.UsedNames);

        Assert.Multiple(() =>
        {
            Assert.That(saved.GetUsed(ShopPlace.Head), Is.EqualTo(ShopCatalog.BlueCap));
            Assert.Throws<InvalidOperationException>(() => wardrobe.Use(ShopCatalog.Crown));
        });
    }

    [Test]
    public void GoldenSuit_IsAPrizeThatCoinsCannotBuy()
    {
        var wardrobe = new Wardrobe(500, [], []);

        Assert.Multiple(() =>
        {
            Assert.That(wardrobe.Owns(ShopCatalog.GoldenSuit), Is.False);
            Assert.That(wardrobe.CanBuy(ShopCatalog.GoldenSuit), Is.False);
            Assert.Throws<InvalidOperationException>(() => wardrobe.Buy(ShopCatalog.GoldenSuit));
        });
    }

    // The store unlocks the prize again each time it reads the saved data
    [Test]
    public void Unlock_PutsThePrizeOnOnlyTheFirstTime()
    {
        var wardrobe = new Wardrobe(0, [], []);

        wardrobe.Unlock(ShopCatalog.GoldenSuit);
        var isUsedAtFirst = wardrobe.IsUsed(ShopCatalog.GoldenSuit);
        wardrobe.StopUsing(ShopCatalog.GoldenSuit);
        wardrobe.Unlock(ShopCatalog.GoldenSuit);

        Assert.Multiple(() =>
        {
            Assert.That(isUsedAtFirst, Is.True);
            Assert.That(wardrobe.IsUsed(ShopCatalog.GoldenSuit), Is.False);
            Assert.That(wardrobe.Owns(ShopCatalog.GoldenSuit), Is.True);
        });
    }

    [Test]
    public void PickSurpriseCoins_GivesEveryAmountFromThreeToTen()
    {
        var random = new Random(1);

        var amounts = Enumerable.Range(0, 500).Select(_ => CoinCalculator.PickSurpriseCoins(random)).Distinct();

        Assert.That(amounts, Is.EquivalentTo(Enumerable.Range(3, 8)));
    }

    [Test]
    public void Wardrobe_WithDamagedSavedData_KeepsOnlyWhatIsValid()
    {
        var wardrobe = new Wardrobe(-5, [ShopCatalog.Beanie.Name, "Rocket"], [ShopCatalog.Beanie.Name, ShopCatalog.Crown.Name]);

        Assert.Multiple(() =>
        {
            Assert.That(wardrobe.Coins, Is.Zero);
            Assert.That(wardrobe.OwnedNames, Is.EqualTo(new[] { ShopCatalog.Beanie.Name }));
            Assert.That(wardrobe.UsedNames, Is.EqualTo(new[] { ShopCatalog.Beanie.Name }));
        });
    }
}
