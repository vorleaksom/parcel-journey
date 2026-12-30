namespace ParcelJourney.Core.Detective;

public class DetectiveCase
{
    public required string Title { get; init; }

    public required string Story { get; init; }

    public required string SetupSql { get; init; }

    public required IReadOnlyList<CaseTable> Tables { get; init; }

    public required IReadOnlyList<CaseStep> Steps { get; init; }

    public required IReadOnlyList<Suspect> Suspects { get; init; }

    public required string RealLife { get; init; }
}
