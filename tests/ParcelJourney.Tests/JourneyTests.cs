using ParcelJourney.Core;
using ParcelJourney.Core.Destinations;

namespace ParcelJourney.Tests;

public class JourneyTests
{
    [Test]
    public void MoveNext_WithoutProblems_VisitsEveryStepAndDelivers()
    {
        var journey = CreateJourney(DeliveryService.Standard);
        var visitedSteps = new List<JourneyStep> { journey.CurrentStep };

        while (journey.CurrentStep != JourneyStep.Delivery)
        {
            journey.MoveNext();
            visitedSteps.Add(journey.CurrentStep);
        }

        journey.MoveNext();

        Assert.Multiple(() =>
        {
            Assert.That(visitedSteps, Is.EqualTo(Enum.GetValues<JourneyStep>()));
            Assert.That(journey.Status, Is.EqualTo(JourneyStatus.Delivered));
            Assert.That(journey.DaysSpent, Is.EqualTo(DeliveryService.Standard.PromisedDays));
            Assert.That(journey.Happiness, Is.EqualTo(100));
        });
    }

    [Test]
    public void MoveNext_WhenDelivered_Throws()
    {
        var journey = CreateJourney(DeliveryService.Express);
        MoveUntilStopped(journey);

        Assert.Throws<InvalidOperationException>(journey.MoveNext);
    }

    [Test]
    public void MoveNext_WhenProblemIsNotSolved_Throws()
    {
        var journey = CreateJourney(DeliveryService.Standard, ProblemCatalog.CustomsCheck);
        MoveUntilStopped(journey);

        Assert.Multiple(() =>
        {
            Assert.That(journey.CurrentStep, Is.EqualTo(JourneyStep.Customs));
            Assert.That(journey.Status, Is.EqualTo(JourneyStatus.NeedsAction));
            Assert.Throws<InvalidOperationException>(journey.MoveNext);
        });
    }

    [Test]
    public void Solve_AddsDelayAndCost_AndTheJourneyContinues()
    {
        var journey = CreateJourney(DeliveryService.Standard, ProblemCatalog.CustomsCheck);
        MoveUntilStopped(journey);
        var gift = ProblemCatalog.CustomsCheck.Choices.Single(choice => choice.TrustLost > 0);

        journey.Solve(gift);
        MoveUntilStopped(journey);

        Assert.Multiple(() =>
        {
            Assert.That(journey.Status, Is.EqualTo(JourneyStatus.Delivered));
            Assert.That(journey.DaysSpent, Is.EqualTo(DeliveryService.Standard.PromisedDays + 3));
            Assert.That(journey.ExtraCost, Is.EqualTo(10));
            Assert.That(journey.Happiness, Is.EqualTo(50));
        });
    }

    [Test]
    public void Solve_WithChoiceOfAnotherProblem_Throws()
    {
        var journey = CreateJourney(DeliveryService.Standard, ProblemCatalog.CustomsCheck);
        MoveUntilStopped(journey);

        Assert.Throws<ArgumentException>(() => journey.Solve(ProblemCatalog.WrongAddress.Choices[0]));
    }

    [Test]
    public void Solve_WithoutProblem_Throws()
    {
        var journey = CreateJourney(DeliveryService.Standard);

        Assert.Throws<InvalidOperationException>(() => journey.Solve(ProblemCatalog.CustomsCheck.Choices[0]));
    }

    [Test]
    public void Happiness_SameDelay_DropsMoreForExpress()
    {
        var standard = CreateJourney(DeliveryService.Standard, ProblemCatalog.FlightDelay);
        var express = CreateJourney(DeliveryService.Express, ProblemCatalog.FlightDelay);

        foreach (var journey in new[] { standard, express })
        {
            MoveUntilStopped(journey);
            journey.Solve(ProblemCatalog.FlightDelay.Choices[0]);
        }

        Assert.That(express.Happiness, Is.LessThan(standard.Happiness));
    }

    // Three stars must always be possible with one packing mistake or none
    [Test]
    public void Stars_WithTheBestAndTheWorstChoices(
        [Values("Standard", "Express")] string serviceName,
        [ValueSource(nameof(ProblemPairs))] Problem[] problems)
    {
        var service = serviceName == "Express" ? DeliveryService.Express : DeliveryService.Standard;

        var allResults = PlayEveryWay(service, problems);

        Assert.Multiple(() =>
        {
            Assert.That(allResults.Max(journey => journey.Stars), Is.EqualTo(3));
            Assert.That(allResults.Min(journey => journey.Stars), Is.LessThan(3));
            Assert.That(allResults.Select(journey => journey.Happiness), Is.All.InRange(0, 100));
        });
    }

    [TestCase("A surprise tax bill", "Sit on the bill")]
    [TestCase("Nobody is home", "Leave it at the door")]
    public void Stars_WithABadChoice_AreNotThree(string problemTitle, string choiceText)
    {
        var problem = ProblemCatalog.All.Single(item => item.Title == problemTitle);
        var journey = CreateJourney(DeliveryService.Standard, problem);

        MoveUntilStopped(journey);
        journey.Solve(problem.Choices.Single(choice => choice.Text == choiceText));
        MoveUntilStopped(journey);

        Assert.That(journey.Stars, Is.EqualTo(2));
    }

    [Test]
    public void Stars_WithThreePackingMistakes_AreNeverThree()
    {
        var journey = CreateJourney(DeliveryService.Standard, ProblemCatalog.DamagedBox, ProblemCatalog.FlightDelay, ProblemCatalog.CustomsCheck, ProblemCatalog.WrongAddress);

        while (journey.Status != JourneyStatus.Delivered)
        {
            MoveUntilStopped(journey);

            if (journey.ActiveProblem != null)
            {
                journey.Solve(journey.ActiveProblem.Choices.MinBy(choice => choice.DelayDays * 10 + choice.ExtraCost + choice.TrustLost)!);
            }
        }

        Assert.That(journey.Stars, Is.EqualTo(2));
    }

    [Test]
    public void PickRandom_GivesOneProblemForEachMistakeAndOneSurprise(
        [Values] bool hasThinBox,
        [Values] bool hasVagueDescription,
        [Values] bool hasShortAddress)
    {
        var mistakes = new List<PackingMistake>();

        if (hasThinBox)
        {
            mistakes.Add(PackingMistake.ThinBox);
        }

        if (hasVagueDescription)
        {
            mistakes.Add(PackingMistake.VagueDescription);
        }

        if (hasShortAddress)
        {
            mistakes.Add(PackingMistake.ShortAddress);
        }

        for (var seed = 0; seed < 50; seed++)
        {
            var problems = ProblemCatalog.PickRandom(new Random(seed), CreateParcel("headphones", mistakes), []);

            Assert.That(problems.Where(problem => problem.CausedBy != null).Select(problem => problem.CausedBy!.Value), Is.EquivalentTo(mistakes));
            Assert.That(problems, Has.Count.EqualTo(mistakes.Count + 1));
            Assert.That(problems.Select(problem => problem.Step), Is.Unique);
        }
    }

    [Test]
    public void PickRandom_OnlyHeadphonesCanHaveTheBatteryProblem()
    {
        var withHeadphones = PickManyTimes("headphones");
        var withBook = PickManyTimes("book");

        Assert.Multiple(() =>
        {
            Assert.That(withHeadphones, Is.EquivalentTo(ProblemCatalog.All.Where(problem => problem.CausedBy == null && (problem.OnlyIn == null || problem.OnlyIn == DestinationCatalog.Tokyo))));
            Assert.That(withBook, Is.EquivalentTo(withHeadphones.Except([ProblemCatalog.BatteryInside])));
        });
    }

    [Test]
    public void PickRandom_WhenOneSurpriseIsStillNew_PicksIt()
    {
        var metTitles = ProblemCatalog.All.Select(problem => problem.Title).Except([ProblemCatalog.NobodyHome.Title]).ToList();

        for (var seed = 0; seed < 50; seed++)
        {
            var problems = ProblemCatalog.PickRandom(new Random(seed), CreateParcel("book", []), metTitles);

            Assert.That(problems, Is.EqualTo(new[] { ProblemCatalog.NobodyHome }));
        }
    }

    // Every pair that can happen on one journey, in the order of the steps
    private static IEnumerable<Problem[]> ProblemPairs()
    {
        return
            from first in ProblemCatalog.All
            from second in ProblemCatalog.All
            where first.Step < second.Step
            select new[] { first, second };
    }

    // For a player who met every problem, because a new one always comes first
    private static HashSet<Problem> PickManyTimes(string contents)
    {
        var metTitles = ProblemCatalog.All.Select(problem => problem.Title).ToList();

        return Enumerable.Range(0, 200)
            .SelectMany(seed => ProblemCatalog.PickRandom(new Random(seed), CreateParcel(contents, []), metTitles))
            .ToHashSet();
    }

    private static Parcel CreateParcel(string contents, IReadOnlyList<PackingMistake> mistakes)
    {
        return new Parcel(contents, DeliveryService.Standard)
        {
            Mistakes = mistakes
        };
    }

    private static Journey CreateJourney(DeliveryService service, params Problem[] problems)
    {
        return new Journey(new Parcel("book", service), problems);
    }

    private static void MoveUntilStopped(Journey journey)
    {
        while (journey.Status == JourneyStatus.InTransit)
        {
            journey.MoveNext();
        }
    }

    private static List<Journey> PlayEveryWay(DeliveryService service, Problem[] problems)
    {
        var results = new List<Journey>();

        foreach (var first in problems[0].Choices)
        {
            foreach (var second in problems[1].Choices)
            {
                var journey = CreateJourney(service, problems);
                MoveUntilStopped(journey);
                journey.Solve(first);
                MoveUntilStopped(journey);
                journey.Solve(second);
                MoveUntilStopped(journey);
                results.Add(journey);
            }
        }

        return results;
    }
}
