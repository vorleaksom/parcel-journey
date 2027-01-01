using ParcelJourney.Core.Destinations;

namespace ParcelJourney.Core;

public class Problem
{
    public required JourneyStep Step { get; init; }

    // Empty when the problem can happen with every item
    public string? OnlyFor { get; init; }

    // Empty when the problem can happen in every city
    public Destination? OnlyIn { get; init; }

    // Empty when the problem has nothing to do with the packing
    public PackingMistake? CausedBy { get; init; }

    public required string Title { get; init; }

    public required string Description { get; init; }

    // A short fact shown after the visitor makes a choice
    public required string RealLife { get; init; }

    public required IReadOnlyList<ProblemChoice> Choices { get; init; }
}
