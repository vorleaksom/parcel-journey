using ParcelJourney.Core.Sorting;

namespace ParcelJourney.Core.Boxes;

public record BoxParcel(string City, Country Country, int Weight)
{
    // The parcel that the player sends in this journey
    public bool IsYours { get; init; }
}
