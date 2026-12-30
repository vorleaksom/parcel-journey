namespace ParcelJourney.Core;

public record Parcel(string Contents, DeliveryService Service)
{
    public IReadOnlyList<PackingMistake> Mistakes { get; init; } = [];
}
