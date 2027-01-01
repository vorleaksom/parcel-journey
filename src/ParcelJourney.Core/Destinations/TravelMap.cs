namespace ParcelJourney.Core.Destinations;

// The best stars for each city, and the cities that are open
public class TravelMap
{
    public const int StarsToOpenNext = 2;

    private const int MaxStars = 3;
    private const char Separator = ':';

    private readonly Dictionary<Destination, int> _stars = [];

    public TravelMap(IEnumerable<string> savedStars)
    {
        Restore(savedStars);
    }

    // For example "Tokyo:3"
    public IEnumerable<string> SavedStars
    {
        get { return _stars.Select(city => $"{city.Key.City}{Separator}{city.Value}"); }
    }

    // The newest open city without a delivery, or the first city
    public Destination Suggested
    {
        get { return DestinationCatalog.All.FirstOrDefault(city => IsOpen(city) && GetStars(city) == 0) ?? DestinationCatalog.All[0]; }
    }

    public void Restore(IEnumerable<string> savedStars)
    {
        _stars.Clear();

        foreach (var parts in savedStars.Select(text => text.Split(Separator)))
        {
            // Old or damaged saved data can hold wrong values
            var city = DestinationCatalog.All.FirstOrDefault(city => city.City == parts[0]);
            if (city != null && parts.Length == 2 && int.TryParse(parts[1], out var stars) && stars is >= 1 and <= MaxStars)
            {
                _stars[city] = stars;
            }
        }
    }

    public int GetStars(Destination city)
    {
        return _stars.GetValueOrDefault(city);
    }

    public bool IsOpen(Destination city)
    {
        var previous = GetPrevious(city);

        return previous == null || GetStars(previous) >= StarsToOpenNext;
    }

    public Destination? GetPrevious(Destination city)
    {
        return DestinationCatalog.All.TakeWhile(other => other != city).LastOrDefault();
    }

    // Returns the city that this delivery opened
    public Destination? Add(Journey journey)
    {
        if (journey.Status != JourneyStatus.Delivered)
        {
            throw new InvalidOperationException("The parcel is not delivered yet.");
        }

        var city = journey.Parcel.Destination;
        var closed = DestinationCatalog.All.Where(other => !IsOpen(other)).ToList();
        _stars[city] = Math.Max(GetStars(city), journey.Stars);

        return closed.FirstOrDefault(IsOpen);
    }
}
