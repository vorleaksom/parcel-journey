using ParcelJourney.Core.Destinations;

namespace ParcelJourney.Core;

public record Parcel(string Contents, DeliveryService Service)
{
    public Destination Destination { get; init; } = DestinationCatalog.Tokyo;

    public IReadOnlyList<PackingMistake> Mistakes { get; init; } = [];
}
