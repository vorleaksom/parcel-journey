using ParcelJourney.Core.Sorting;

namespace ParcelJourney.Core.Destinations;

public static class DestinationCatalog
{
    public static readonly Destination Tokyo = new("Tokyo", SortingCatalog.Japan, 35.68, 139.69)
    {
        Comment = "Tokyo! I hear the fish is excellent.",
        GoodToKnow = "In Japan, goods worth 10,000 yen or less are usually free of duty and consumption tax. Some goods, such as leather bags, are an exception."
    };

    public static readonly Destination Sydney = new("Sydney", SortingCatalog.Australia, -33.87, 151.21)
    {
        SurpriseCount = 2,
        StartsWithBoxes = true,
        Comment = "Sydney! Do kangaroos chase cats?",
        GoodToKnow = "Australia protects its plants and animals. Never use straw or dried plants as padding. Paper and foam are fine."
    };

    public static readonly Destination Paris = new("Paris", SortingCatalog.France, 48.86, 2.35)
    {
        SurpriseCount = 2,
        Comment = "Paris! One croissant for me, please.",
        GoodToKnow = "Since July 2026, small online orders sent to the EU are no longer free of duty. Each type of item costs €3 when the parcel is worth €150 or less."
    };

    // Each city opens after a good delivery to the one before it
    public static readonly IReadOnlyList<Destination> All = [Tokyo, Sydney, Paris];
}
