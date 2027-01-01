namespace ParcelJourney.Core.Destinations;

// The belt and the packing game take turns at the export hub, and each city has its own turns
public class HubTurns
{
    private readonly HashSet<string> _switchedCities = [];

    // The cities where the next game is not the first one of the city
    public IReadOnlyCollection<string> SwitchedCities
    {
        get { return _switchedCities; }
    }

    public void Restore(IEnumerable<string> switchedCities)
    {
        _switchedCities.Clear();

        // Old or damaged saved data can hold other words
        _switchedCities.UnionWith(switchedCities.Intersect(DestinationCatalog.All.Select(city => city.City)));
    }

    // Returns true when the packing game is next, and false for the belt
    public bool TakeBoxTurn(Destination destination)
    {
        // Nothing to remove means that the first game of the city is next
        if (_switchedCities.Remove(destination.City))
        {
            return !destination.StartsWithBoxes;
        }

        _switchedCities.Add(destination.City);

        return destination.StartsWithBoxes;
    }
}
