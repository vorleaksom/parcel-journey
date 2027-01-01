using ParcelJourney.Core.Sorting;

namespace ParcelJourney.Core.Destinations;

public record Destination(string City, Country Country, double Latitude, double Longitude)
{
    // Problems that do not come from the packing. More of them make the city harder
    public int SurpriseCount { get; init; } = 1;

    // The first game at the export hub on the way to this city, packing boxes or the belt
    public bool StartsWithBoxes { get; init; }

    // What the cat says when the player chooses the city
    public required string Comment { get; init; }

    // A short customs fact about the country
    public required string GoodToKnow { get; init; }
}
