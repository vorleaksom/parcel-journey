using ParcelJourney.Core;
using ParcelJourney.Core.Customs;
using ParcelJourney.Core.Detective;

namespace ParcelJourney.Tests;

public class PlayerProgressTests
{
    [Test]
    public void AddJourney_ExpressWithoutDelay_GivesThreeBadgesOnlyOnce()
    {
        var progress = new PlayerProgress([], []);

        var first = progress.AddJourney(Deliver(DeliveryService.Express, choice => choice.DelayDays == 0, ProblemCatalog.FlightDelay));
        var second = progress.AddJourney(Deliver(DeliveryService.Express, choice => choice.DelayDays == 0, ProblemCatalog.FlightDelay));

        Assert.Multiple(() =>
        {
            Assert.That(first, Is.EquivalentTo(new[] { BadgeCatalog.PerfectDelivery, BadgeCatalog.SpeedyCourier, BadgeCatalog.HappyCustomer }));
            Assert.That(second, Is.Empty);
        });
    }

    [Test]
    public void AddJourney_LateWithABadChoice_GivesNoBadge()
    {
        var progress = new PlayerProgress([], []);

        var badges = progress.AddJourney(Deliver(DeliveryService.Standard, choice => choice.TrustLost > 0, ProblemCatalog.CustomsCheck));

        Assert.That(badges, Is.Empty);
    }

    [Test]
    public void AddJourney_WithTheLastMissingProblem_GivesJourneyMaster()
    {
        var otherTitles = ProblemCatalog.All.Select(problem => problem.Title).Except([ProblemCatalog.NobodyHome.Title]);
        var progress = new PlayerProgress([], otherTitles);

        var badges = progress.AddJourney(Deliver(DeliveryService.Standard, _ => true, ProblemCatalog.NobodyHome));

        Assert.That(badges, Does.Contain(BadgeCatalog.JourneyMaster));
    }

    [Test]
    public void AddJourney_BeforeDelivery_Throws()
    {
        var progress = new PlayerProgress([], []);
        var journey = new Journey(new Parcel("book", DeliveryService.Standard), []);

        Assert.Throws<InvalidOperationException>(() => progress.AddJourney(journey));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void AddChecklist_GivesCustomsExpertOnlyForAPerfectScore(bool isPerfect)
    {
        var progress = new PlayerProgress([], []);
        var checklist = new DocumentChecklist(DocumentCatalog.Scenarios);

        while (!checklist.IsFinished)
        {
            var needed = checklist.CurrentScenario.Answers.Where(answer => answer.Need == DocumentNeed.Needed).ToList();

            foreach (var answer in isPerfect ? needed : needed.Take(1))
            {
                checklist.Toggle(answer.Document);
            }

            checklist.Check();
            checklist.MoveNext();
        }

        progress.AddChecklist(checklist);

        Assert.That(progress.Has(BadgeCatalog.CustomsExpert), Is.EqualTo(isPerfect));
    }

    [Test]
    public void SavedNames_ThatNoLongerExist_AreIgnored()
    {
        var progress = new PlayerProgress(["", "Old badge", "Happy Customer"], ["", "Old problem"], ["", "The missing parcel", CaseCatalog.ColdPaws.Title]);

        Assert.Multiple(() =>
        {
            Assert.That(progress.BadgeNames, Is.EqualTo(new[] { "Happy Customer" }));
            Assert.That(progress.ProblemTitles, Is.Empty);
            Assert.That(progress.SolvedCaseTitles, Is.EqualTo(new[] { CaseCatalog.ColdPaws.Title }));
        });
    }

    private static Journey Deliver(DeliveryService service, Func<ProblemChoice, bool> pick, Problem problem)
    {
        var journey = new Journey(new Parcel("book", service), [problem]);

        while (journey.Status != JourneyStatus.Delivered)
        {
            if (journey.ActiveProblem != null)
            {
                journey.Solve(journey.ActiveProblem.Choices.First(pick));
                continue;
            }

            journey.MoveNext();
        }

        return journey;
    }
}
