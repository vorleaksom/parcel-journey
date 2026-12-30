namespace ParcelJourney.Core.Customs;

public class QuizQuestion
{
    public required string Text { get; init; }

    public required IReadOnlyList<string> Answers { get; init; }

    public required string CorrectAnswer { get; init; }

    public required string Explanation { get; init; }
}
