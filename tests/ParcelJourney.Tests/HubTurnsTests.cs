using ParcelJourney.Core.Destinations;

namespace ParcelJourney.Tests;

public class HubTurnsTests
{
    [Test]
    public void TakeBoxTurn_TwoTripsToACity_GiveBothGames([Values("Tokyo", "Sydney", "Paris")] string cityName)
    {
        var city = DestinationCatalog.All.Single(city => city.City == cityName);
        var turns = new HubTurns();

        var games = new[] { turns.TakeBoxTurn(city), turns.TakeBoxTurn(city) };

        Assert.That(games, Is.EquivalentTo(new[] { true, false }));
    }

    [Test]
    public void TakeBoxTurn_SwitchingBetweenTwoCities_ChangesTheGameInBoth()
    {
        var turns = new HubTurns();

        var tokyo = turns.TakeBoxTurn(DestinationCatalog.Tokyo);
        var sydney = turns.TakeBoxTurn(DestinationCatalog.Sydney);

        Assert.Multiple(() =>
        {
            Assert.That(tokyo, Is.False);
            Assert.That(sydney, Is.True);
            Assert.That(turns.TakeBoxTurn(DestinationCatalog.Tokyo), Is.True);
            Assert.That(turns.TakeBoxTurn(DestinationCatalog.Sydney), Is.False);
        });
    }

    [Test]
    public void Restore_KeepsTheTurnsAndIgnoresOldWords()
    {
        var turns = new HubTurns();

        turns.Restore(["", "boxes", "Tokyo"]);

        Assert.Multiple(() =>
        {
            Assert.That(turns.SwitchedCities, Is.EqualTo(new[] { "Tokyo" }));
            Assert.That(turns.TakeBoxTurn(DestinationCatalog.Tokyo), Is.True);
        });
    }
}
