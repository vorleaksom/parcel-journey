using ParcelJourney.Core.Detective;

namespace ParcelJourney.Tests;

public class CaseDeskTests
{
    private static readonly string[] AllTitles = CaseCatalog.All.Select(item => item.Title).ToArray();

    [Test]
    public void FirstCase_IsTheOnlyNewCase()
    {
        for (var seed = 0; seed < 20; seed++)
        {
            Assert.That(Open(seed, CaseCatalog.LightBox).Current.Case, Is.EqualTo(CaseCatalog.LightBox));
        }
    }

    [Test]
    public void OpenNext_WhenAllAreSolved_NeverRepeatsTheCurrentCase()
    {
        for (var seed = 0; seed < 50; seed++)
        {
            var desk = Open(seed);
            var closed = desk.Current.Case;
            Miss(desk.Current);
            desk.OpenNext(AllTitles);

            Assert.That(desk.Current.Case, Is.Not.EqualTo(closed));
        }
    }

    [Test]
    public void Return_KeepsTheCluesAndThePaws()
    {
        var desk = new CaseDesk(new Random(1), []);
        var skipped = desk.Current;
        skipped.FindLastScan(skipped.Case.Scans[^1]);
        skipped.Check(ParcelCheck.Photo);
        desk.Skip([]);
        var second = desk.Current;
        desk.Return(skipped);

        Assert.Multiple(() =>
        {
            Assert.That(desk.Current, Is.SameAs(skipped));
            Assert.That(desk.Current.PawsLeft, Is.EqualTo(Investigation.MaxPaws - 1));
            Assert.That(desk.Current.Checks, Is.EqualTo(new[] { ParcelCheck.Photo }));
            Assert.That(desk.Waiting, Is.EqualTo(new[] { second }));
        });
    }

    [Test]
    public void Return_AfterAClosedCase_DoesNotPutItInTheRow()
    {
        var desk = new CaseDesk(new Random(1), []);
        var skipped = desk.Current;
        desk.Skip([]);
        Miss(desk.Current);
        desk.Return(skipped);

        Assert.That(desk.Waiting, Is.Empty);
    }

    [Test]
    public void Skip_ShowsEveryCaseOnceAndThenTheFirstOneAgain()
    {
        var desk = new CaseDesk(new Random(1), []);
        var first = desk.Current;
        var seen = new List<DetectiveCase> { first.Case };

        for (var count = 1; count < CaseCatalog.All.Count; count++)
        {
            desk.Skip([]);
            seen.Add(desk.Current.Case);
        }

        desk.Skip([]);

        Assert.Multiple(() =>
        {
            Assert.That(seen, Is.EquivalentTo(CaseCatalog.All));
            Assert.That(desk.Current, Is.SameAs(first));
            Assert.That(desk.Waiting, Has.Count.EqualTo(CaseCatalog.All.Count - 1));
        });
    }

    [Test]
    public void OpenNext_TakesAWaitingCaseBeforeASolvedOne()
    {
        var desk = Open(1, CaseCatalog.LightBox, CaseCatalog.ColdPaws);
        var skipped = desk.Current;
        desk.Skip(TitlesWithout(CaseCatalog.LightBox, CaseCatalog.ColdPaws));
        Miss(desk.Current);
        desk.OpenNext(TitlesWithout(skipped.Case));

        Assert.Multiple(() =>
        {
            Assert.That(desk.Current, Is.SameAs(skipped));
            Assert.That(desk.Waiting, Is.Empty);
        });
    }

    [Test]
    public void Skip_AfterTheRightAnswer_IsNotPossible()
    {
        var desk = new CaseDesk(new Random(1), []);
        desk.Current.FindLastScan(desk.Current.Case.Scans[^1]);
        desk.Current.Check(ParcelCheck.Photo);
        desk.Current.Answer(desk.Current.Case.Fate);

        Assert.That(() => desk.Skip([]), Throws.InvalidOperationException);
    }

    private static CaseDesk Open(int seed, params DetectiveCase[] newCases)
    {
        return new CaseDesk(new Random(seed), TitlesWithout(newCases));
    }

    private static string[] TitlesWithout(params DetectiveCase[] newCases)
    {
        return AllTitles.Except(newCases.Select(item => item.Title)).ToArray();
    }

    private static void Miss(Investigation investigation)
    {
        investigation.FindLastScan(investigation.Case.Scans[^1]);
        investigation.Check(ParcelCheck.Photo);
        var wrong = Enum.GetValues<ParcelFate>().First(fate => fate != investigation.Case.Fate);

        while (!investigation.IsMissed)
        {
            investigation.Answer(wrong);
        }
    }
}
