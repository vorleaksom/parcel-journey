using ParcelJourney.Core;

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

    // Three stars must always be possible, whatever problems the visitor gets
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

    [Test]
    public void PickRandom_ReturnsProblemsAtDifferentSteps()
    {
        for (var seed = 0; seed < 200; seed++)
        {
            var problems = ProblemCatalog.PickRandom(new Random(seed), "headphones");

            Assert.That(problems, Has.Count.EqualTo(ProblemCatalog.ProblemsPerJourney));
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
            Assert.That(withHeadphones, Is.EquivalentTo(ProblemCatalog.All));
            Assert.That(withBook, Is.EquivalentTo(ProblemCatalog.All.Except([ProblemCatalog.BatteryInside])));
        });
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

    private static HashSet<Problem> PickManyTimes(string contents)
    {
        return Enumerable.Range(0, 200)
            .SelectMany(seed => ProblemCatalog.PickRandom(new Random(seed), contents))
            .ToHashSet();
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
