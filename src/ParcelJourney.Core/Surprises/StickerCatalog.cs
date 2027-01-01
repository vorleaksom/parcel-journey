using ParcelJourney.Core.Destinations;

namespace ParcelJourney.Core.Surprises;

public static class StickerCatalog
{
    public static readonly IReadOnlyList<Sticker> All =
    [
        new("🧦", "Lost sock", JourneyStep.OrderPlaced, "So this is where the other one went."),
        new("🥭", "Ripe mango", JourneyStep.PickedUp, "It fell from a tree in Phnom Penh. Lucky catch!"),
        new("🐱", "Sleepy kitten", JourneyStep.ExportHub, "The label says: do not wake before Monday."),
        new("🐦", "Lazy bird", JourneyStep.Flight, "It has wings, but it likes the plane more."),
        new("🦆", "Serious duck", JourneyStep.Customs, "All its documents are in order."),
        new("🍡", "Sweet dango", JourneyStep.Delivery, "A warm welcome from Tokyo.") { City = DestinationCatalog.Tokyo },
        new("🐨", "Sleepy koala", JourneyStep.Delivery, "Woke up to say hello, then went back to sleep.") { City = DestinationCatalog.Sydney },
        new("🥖", "Long baguette", JourneyStep.Delivery, "It did not fit in the box. It never fits in the box.") { City = DestinationCatalog.Paris }
    ];
}
