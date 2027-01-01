namespace ParcelJourney.Core.Detective;

public class DetectiveCase
{
    public required string Title { get; init; }

    // Harder cases give more
    public required int Coins { get; init; }

    public required string Story { get; init; }

    public required string SetupSql { get; init; }

    public required IReadOnlyList<CaseTable> Tables { get; init; }

    public required IReadOnlyList<string> SqlWords { get; init; }

    // What the player learns here
    public required IReadOnlyList<string> Skills { get; init; }

    public required IReadOnlyList<CaseStep> Steps { get; init; }

    public required string FinalQuestion { get; init; }

    public required IReadOnlyList<Suspect> Suspects { get; init; }

    // What the guilty cat has to do now
    public required string Sentence { get; init; }

    public required string RealLife { get; init; }
}
