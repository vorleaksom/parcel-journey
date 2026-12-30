using ParcelJourney.Core.Customs;

namespace ParcelJourney.Tests;

public class QuizTests
{
    [Test]
    public void EveryCatalogQuestion_CanBeAnsweredCorrectly()
    {
        var quiz = new Quiz(QuizCatalog.All);

        while (!quiz.IsFinished)
        {
            Assert.That(quiz.CurrentQuestion.Answers, Is.Unique);
            quiz.Answer(quiz.CurrentQuestion.CorrectAnswer);
            quiz.MoveNext();
        }

        Assert.That(quiz.Score, Is.EqualTo(QuizCatalog.All.Count));
    }

    [Test]
    public void Answer_WhenWrong_DoesNotAddToTheScore()
    {
        var quiz = new Quiz(QuizCatalog.All);

        quiz.Answer("Gift");

        Assert.Multiple(() =>
        {
            Assert.That(quiz.IsCorrect, Is.False);
            Assert.That(quiz.Score, Is.Zero);
        });
    }

    [Test]
    public void Answer_Twice_Throws()
    {
        var quiz = new Quiz(QuizCatalog.All);
        quiz.Answer("Gift");

        Assert.Throws<InvalidOperationException>(() => quiz.Answer("Wool cat toy"));
    }

    [Test]
    public void MoveNext_WithoutAnswer_Throws()
    {
        var quiz = new Quiz(QuizCatalog.All);

        Assert.Throws<InvalidOperationException>(quiz.MoveNext);
    }
}
