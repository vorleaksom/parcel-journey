namespace ParcelJourney.Core.Detective;

public class CaseStep
{
    public required string Question { get; init; }

    public required string Lesson { get; init; }

    public required CaseTable Table { get; init; }

    public required string StartQuery { get; init; }

    public required string Hint { get; init; }

    public required string Solution { get; init; }

    // The step is solved when the result shows the clue without too many other rows
    public required string Clue { get; init; }

    public required int MaxRows { get; init; }

    public required string Found { get; init; }
}
