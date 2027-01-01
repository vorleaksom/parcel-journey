using ParcelJourney.Core;
using ParcelJourney.Core.Destinations;

namespace ParcelJourney.Tests;

public class TravelMapTests
{
    [Test]
    public void Add_WithTwoStars_OpensTheNextCityOnlyOnce()
    {
        var map = new TravelMap([]);

        var opened = map.Add(Deliver(DestinationCatalog.Tokyo, trustLost: 60));
        var openedAgain = map.Add(Deliver(DestinationCatalog.Tokyo, trustLost: 0));

        Assert.Multiple(() =>
        {
            Assert.That(opened, Is.EqualTo(DestinationCatalog.Sydney));
            Assert.That(openedAgain, Is.Null);
            Assert.That(map.IsOpen(DestinationCatalog.Paris), Is.False);
            Assert.That(map.Suggested, Is.EqualTo(DestinationCatalog.Sydney));
        });
    }

    [Test]
    public void Add_WithOneStar_OpensNothingAndKeepsTheBestStars()
    {
        var map = new TravelMap([]);

        var opened = map.Add(Deliver(DestinationCatalog.Tokyo, trustLost: 90));
        map.Add(Deliver(DestinationCatalog.Tokyo, trustLost: 0));
        map.Add(Deliver(DestinationCatalog.Tokyo, trustLost: 90));

        Assert.Multiple(() =>
        {
            Assert.That(opened, Is.Null);
            Assert.That(map.GetStars(DestinationCatalog.Tokyo), Is.EqualTo(3));
        });
    }

    [Test]
    public void Restore_WithDamagedSavedData_KeepsOnlyWhatIsValid()
    {
        var map = new TravelMap(["", "Atlantis:3", "Sydney:9", "Paris", "Tokyo:2"]);

        Assert.Multiple(() =>
        {
            Assert.That(map.SavedStars, Is.EqualTo(new[] { "Tokyo:2" }));
            Assert.That(map.IsOpen(DestinationCatalog.Sydney), Is.True);
        });
    }

    [Test]
    public void PickRandom_CityProblem_ComesFirstWithOneMoreSurprise([Range(1, 10)] int seed)
    {
        var paris = ProblemCatalog.PickRandom(new Random(seed), CreateParcel(DestinationCatalog.Paris), []);
        var sydney = ProblemCatalog.PickRandom(new Random(seed), CreateParcel(DestinationCatalog.Sydney), []);
        var tokyo = ProblemCatalog.PickRandom(new Random(seed), CreateParcel(DestinationCatalog.Tokyo), []);

        Assert.Multiple(() =>
        {
            Assert.That(paris, Has.Count.EqualTo(2));
            Assert.That(paris[0], Is.EqualTo(ProblemCatalog.DoorCode));
            Assert.That(paris[1].Step, Is.Not.EqualTo(JourneyStep.Delivery));
            Assert.That(sydney, Has.Count.EqualTo(2));
            Assert.That(sydney[0], Is.EqualTo(ProblemCatalog.StrawPadding));
            Assert.That(sydney[1].Step, Is.Not.EqualTo(JourneyStep.Customs));
            Assert.That(tokyo.Single().OnlyIn, Is.Null);
        });
    }

    // Only the flight has no problem from the packing
    [Test]
    public void PickRandom_WithEveryPackingMistake_AddsOnlyTheSurpriseThatFits()
    {
        var parcel = CreateParcel(DestinationCatalog.Paris) with
        {
            Mistakes = [PackingMistake.ThinBox, PackingMistake.VagueDescription, PackingMistake.ShortAddress]
        };

        var problems = ProblemCatalog.PickRandom(new Random(1), parcel, []);

        Assert.Multiple(() =>
        {
            Assert.That(problems, Has.Count.EqualTo(4));
            Assert.That(problems.Select(problem => problem.Step), Is.Unique);
        });
    }

    private static Parcel CreateParcel(Destination city)
    {
        return new Parcel("book", DeliveryService.Standard)
        {
            Destination = city
        };
    }

    private static Journey Deliver(Destination city, int trustLost)
    {
        var choice = new ProblemChoice
        {
            Text = "Nap",
            Result = "Num Num took a nap.",
            TrustLost = trustLost
        };
        var problem = new Problem
        {
            Step = JourneyStep.Customs,
            Title = "Test",
            Description = "Test",
            RealLife = "Test",
            Choices = [choice]
        };
        var journey = new Journey(CreateParcel(city), [problem]);

        while (journey.Status != JourneyStatus.Delivered)
        {
            if (journey.ActiveProblem == null)
            {
                journey.MoveNext();
            }
            else
            {
                journey.Solve(choice);
            }
        }

        return journey;
    }
}
