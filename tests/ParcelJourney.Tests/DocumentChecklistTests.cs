using ParcelJourney.Core.Customs;

namespace ParcelJourney.Tests;

public class DocumentChecklistTests
{
    [Test]
    public void PerfectAnswers_GiveTheMaximumScore()
    {
        var checklist = new DocumentChecklist(DocumentCatalog.Scenarios);

        while (!checklist.IsFinished)
        {
            foreach (var answer in checklist.CurrentScenario.Answers.Where(answer => answer.Need == DocumentNeed.Needed))
            {
                checklist.Toggle(answer.Document);
            }

            checklist.Check();
            checklist.MoveNext();
        }

        Assert.That(checklist.Score, Is.EqualTo(checklist.MaxScore));
    }

    [Test]
    public void Check_TickingEverything_LosesPointsForDocumentsThatAreNotNeeded()
    {
        var checklist = new DocumentChecklist(DocumentCatalog.Scenarios);

        foreach (var answer in checklist.CurrentScenario.Answers)
        {
            checklist.Toggle(answer.Document);
        }

        checklist.Check();

        // The permit and the certificate of origin are not needed for one cat toy
        Assert.That(checklist.ScenarioScore, Is.EqualTo(4));
    }

    [Test]
    public void OptionalDocument_IsCorrectWithAndWithoutTick()
    {
        var checklist = new DocumentChecklist(DocumentCatalog.Scenarios);
        var packingList = checklist.CurrentScenario.Answers.Single(answer => answer.Need == DocumentNeed.Optional);

        var withoutTick = checklist.IsCorrect(packingList);
        checklist.Toggle(packingList.Document);
        var withTick = checklist.IsCorrect(packingList);

        Assert.That(new[] { withoutTick, withTick }, Is.All.True);
    }

    [Test]
    public void MoveNext_ClearsTheTicks()
    {
        var checklist = new DocumentChecklist(DocumentCatalog.Scenarios);
        checklist.Toggle(DocumentCatalog.Invoice);
        checklist.Check();

        checklist.MoveNext();

        Assert.That(checklist.IsTicked(DocumentCatalog.Invoice), Is.False);
    }

    [Test]
    public void WrongOrder_Throws()
    {
        var checklist = new DocumentChecklist(DocumentCatalog.Scenarios);

        Assert.Throws<InvalidOperationException>(checklist.MoveNext);

        checklist.Toggle(DocumentCatalog.Invoice);
        checklist.Check();

        Assert.Throws<InvalidOperationException>(checklist.Check);
        Assert.Throws<InvalidOperationException>(() => checklist.Toggle(DocumentCatalog.Invoice));
    }

    [Test]
    public void Check_WithoutAnyTick_ThrowsAndGivesNoPoints()
    {
        var checklist = new DocumentChecklist(DocumentCatalog.Scenarios);

        Assert.Throws<InvalidOperationException>(checklist.Check);
        Assert.That(checklist.IsChecked, Is.False);
        Assert.That(checklist.Score, Is.Zero);
    }

    [Test]
    public void EveryScenario_AsksAboutTheSameSixDocuments()
    {
        foreach (var scenario in DocumentCatalog.Scenarios)
        {
            var documents = scenario.Answers.Select(answer => answer.Document).ToList();

            Assert.That(documents, Has.Count.EqualTo(6).And.Unique);
        }
    }
}
