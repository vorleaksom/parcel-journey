namespace ParcelJourney.Core.Detective;

public class CaseStep
{
    public required string Question { get; init; }

    public required string Lesson { get; init; }

    public required IReadOnlyList<CaseTable> Tables { get; init; }

    // Tables and columns that the player can add with a tap
    public required IReadOnlyList<string> Names { get; init; }

    // Two rows that show how JOIN works
    public JoinExample? Example { get; init; }

    public required string StartQuery { get; init; }

    public required string Hint { get; init; }

    public required string Solution { get; init; }

    // The step is solved when the result shows every clue without too many other rows
    public required IReadOnlyList<string> Clues { get; init; }

    public required int MaxRows { get; init; }

    public required string Found { get; init; }
}
