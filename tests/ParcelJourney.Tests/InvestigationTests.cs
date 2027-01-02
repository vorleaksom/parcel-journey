using ParcelJourney.Core;
using ParcelJourney.Core.Detective;

namespace ParcelJourney.Tests;

public class InvestigationTests
{
    private static IEnumerable<TestCaseData> Cases
    {
        get { return CaseCatalog.All.Select(detectiveCase => new TestCaseData(detectiveCase).SetArgDisplayNames(detectiveCase.Title)); }
    }

    [TestCaseSource(nameof(Cases))]
    public void EveryCase_HasAllTheCluesAndOneBestHelp(DetectiveCase detectiveCase)
    {
        Assert.Multiple(() =>
        {
            Assert.That(detectiveCase.Clues.Keys, Is.EquivalentTo(Enum.GetValues<ParcelCheck>()));
            Assert.That(detectiveCase.Helps.Count(help => help.IsBest), Is.EqualTo(1));
            Assert.That(detectiveCase.Scans, Is.Ordered.By(nameof(CaseScan.Day)).Then.By(nameof(CaseScan.Time)));
            Assert.That(detectiveCase.Scans, Is.Unique);
            Assert.That(detectiveCase.Scans, Has.Count.GreaterThan(2), "Two scans are too easy");
            Assert.That(detectiveCase.Thief != null, Is.EqualTo(detectiveCase.Fate == ParcelFate.TakenByCat));
        });
    }

    // Otherwise a player can skip an answer that is never right
    [Test]
    public void EveryFate_HasACase()
    {
        Assert.That(CaseCatalog.All.Select(item => item.Fate).Distinct(), Is.EquivalentTo(Enum.GetValues<ParcelFate>()));
    }

    // A solved case is saved by its title
    [Test]
    public void Titles_AreUnique()
    {
        Assert.That(CaseCatalog.All.Select(item => item.Title), Is.Unique);
    }

    [Test]
    public void Check_BeforeTheLastScanIsFound_Throws()
    {
        var investigation = Open(CaseCatalog.ColdPaws);

        Assert.Multiple(() =>
        {
            Assert.That(investigation.FindLastScan(CaseCatalog.ColdPaws.Scans[0]), Is.False);
            Assert.Throws<InvalidOperationException>(() => investigation.Check(ParcelCheck.Photo));
            Assert.That(investigation.PawsLeft, Is.EqualTo(Investigation.MaxPaws));
        });
    }

    [Test]
    public void Answer_WithoutAnyClue_Throws()
    {
        var investigation = OpenWithLastScan(CaseCatalog.ColdPaws);

        Assert.Throws<InvalidOperationException>(() => investigation.Answer(ParcelFate.OtherHouse));
    }

    [Test]
    public void Check_TheSameTwice_Throws()
    {
        var investigation = OpenWithLastScan(CaseCatalog.ColdPaws);
        investigation.Check(ParcelCheck.Photo);

        Assert.Throws<InvalidOperationException>(() => investigation.Check(ParcelCheck.Photo));
    }

    [TestCase(1, 0, true, 10)]
    [TestCase(1, 0, false, 7)]
    [TestCase(2, 1, true, 8)]
    [TestCase(5, 0, true, 6)]
    public void Coins_CountTheAnswerThePawsLeftAndTheHelp(int checks, int wrongAnswers, bool isBestHelp, int coins)
    {
        var investigation = Solve(CaseCatalog.ColdPaws, checks, wrongAnswers, isBestHelp);

        Assert.That(investigation.Coins, Is.EqualTo(coins));
    }

    [Test]
    public void WrongAnswer_WithoutPaws_ClosesTheCaseWithoutCoins()
    {
        var investigation = OpenWithLastScan(CaseCatalog.ColdPaws);

        foreach (var check in Enum.GetValues<ParcelCheck>().Take(Investigation.MaxPaws))
        {
            investigation.Check(check);
        }

        var isRight = investigation.Answer(ParcelFate.Lost);

        Assert.Multiple(() =>
        {
            Assert.That(isRight, Is.False);
            Assert.That(investigation.IsMissed, Is.True);
            Assert.That(investigation.IsClosed, Is.True);
            Assert.That(investigation.Coins, Is.Zero);
            Assert.Throws<InvalidOperationException>(() => new PlayerProgress([], []).AddCase(investigation));
        });
    }

    [Test]
    public void WrongAnswer_ThatTakesTheLastPaw_LeavesOneLastGuess()
    {
        var investigation = OpenWithLastScan(CaseCatalog.ColdPaws);

        foreach (var check in Enum.GetValues<ParcelCheck>().Take(Investigation.MaxPaws - 1))
        {
            investigation.Check(check);
        }

        investigation.Answer(ParcelFate.Lost);

        Assert.Multiple(() =>
        {
            Assert.That(investigation.PawsLeft, Is.Zero);
            Assert.That(investigation.Answer(ParcelFate.OtherHouse), Is.True);
        });
    }

    [Test]
    public void AddCase_GivesTheDetectiveBadgeOnlyOnce()
    {
        var progress = new PlayerProgress([], []);

        var first = progress.AddCase(Solve(CaseCatalog.ColdPaws, 1, 0, isBestHelp: true));
        var second = progress.AddCase(Solve(CaseCatalog.LightBox, 1, 0, isBestHelp: true));

        Assert.Multiple(() =>
        {
            Assert.That(first, Is.EqualTo(new[] { BadgeCatalog.ParcelDetective }));
            Assert.That(second, Is.Empty);
            Assert.That(progress.HasSolved(CaseCatalog.ColdPaws), Is.True);
            Assert.That(progress.HasSolved(CaseCatalog.NoName), Is.False);
        });
    }

    [Test]
    public void AddCase_BeforeTheCustomerGotHelp_Throws()
    {
        var investigation = OpenWithLastScan(CaseCatalog.ColdPaws);
        investigation.Check(ParcelCheck.Photo);
        investigation.Answer(ParcelFate.OtherHouse);

        Assert.Throws<InvalidOperationException>(() => new PlayerProgress([], []).AddCase(investigation));
    }

    private static Investigation Open(DetectiveCase detectiveCase)
    {
        return new Investigation(detectiveCase, new Random(1));
    }

    private static Investigation OpenWithLastScan(DetectiveCase detectiveCase)
    {
        var investigation = Open(detectiveCase);
        investigation.FindLastScan(detectiveCase.Scans[^1]);

        return investigation;
    }

    private static Investigation Solve(DetectiveCase detectiveCase, int checks, int wrongAnswers, bool isBestHelp)
    {
        var investigation = OpenWithLastScan(detectiveCase);

        foreach (var check in Enum.GetValues<ParcelCheck>().Take(checks))
        {
            investigation.Check(check);
        }

        foreach (var fate in Enum.GetValues<ParcelFate>().Where(fate => fate != detectiveCase.Fate).Take(wrongAnswers))
        {
            investigation.Answer(fate);
        }

        investigation.Answer(detectiveCase.Fate);
        investigation.Help(detectiveCase.Helps.First(help => help.IsBest == isBestHelp));

        return investigation;
    }
}
