namespace ParcelJourney.Core;

public class ProblemChoice
{
    public required string Text { get; init; }

    public required string Result { get; init; }

    public int DelayDays { get; init; }

    public int ExtraCost { get; init; }

    // Happiness lost because of a bad idea, on top of the delay and the cost
    public int TrustLost { get; init; }
}
