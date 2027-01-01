namespace ParcelJourney.Core.Sorting;

public record SortingParcel(string City, Country Country)
{
    // The parcel that the player sends in this journey
    public bool IsYours { get; init; }
}
