namespace ParcelJourney.Core.Detective;

public class DetectiveCase
{
    public required string Title { get; init; }

    public required string Customer { get; init; }

    // What the customer says on the phone
    public required string Story { get; init; }

    public required string Item { get; init; }

    public required string City { get; init; }

    public required string Address { get; init; }

    public required string Weight { get; init; }

    public required string LastWeight { get; init; }

    // From the oldest to the newest
    public required IReadOnlyList<CaseScan> Scans { get; init; }

    public required IReadOnlyDictionary<ParcelCheck, string> Clues { get; init; }

    // Empty when nobody delivered the parcel yet
    public DoorPhoto? Photo { get; init; }

    public ShelfState Shelf { get; init; }

    public required ParcelFate Fate { get; init; }

    // Only when a cat took the parcel
    public CatThief? Thief { get; init; }

    public required string Found { get; init; }

    public required IReadOnlyList<HelpChoice> Helps { get; init; }

    public required string RealLife { get; init; }
}
