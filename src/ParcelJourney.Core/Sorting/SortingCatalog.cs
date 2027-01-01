using ParcelJourney.Core.Destinations;

namespace ParcelJourney.Core.Sorting;

public static class SortingCatalog
{
    public const int ParcelCount = 8;

    public static readonly Country Japan = new("🗼", "Japan");

    public static readonly Country France = new("🥐", "France");

    public static readonly Country Australia = new("🦘", "Australia");

    public static readonly IReadOnlyList<Country> Countries = [Japan, France, Australia];

    public static readonly IReadOnlyList<SortingParcel> Parcels =
    [
        new("Tokyo", Japan),
        new("Osaka", Japan),
        new("Kyoto", Japan),
        new("Sapporo", Japan),
        new("Nagoya", Japan),
        new("Paris", France),
        new("Lyon", France),
        new("Nice", France),
        new("Bordeaux", France),
        new("Toulouse", France),
        new("Sydney", Australia),
        new("Melbourne", Australia),
        new("Perth", Australia),
        new("Brisbane", Australia),
        new("Adelaide", Australia)
    ];

    // The player's own parcel comes last, when the belt is at its fastest
    public static IReadOnlyList<SortingParcel> PickRandom(Random random, Destination destination)
    {
        var yours = new SortingParcel(destination.City, destination.Country)
        {
            IsYours = true
        };
        var parcels = Parcels.Where(parcel => parcel.City != destination.City).ToArray();
        random.Shuffle(parcels);

        return [.. parcels.Take(ParcelCount - 1), yours];
    }
}
