using ParcelJourney.Core.Destinations;

namespace ParcelJourney.Core.Surprises;

// The step is where the surprise box with this sticker waits
public record Sticker(string Icon, string Name, JourneyStep Step, string Comment)
{
    // Empty when the sticker can be found on every journey
    public Destination? City { get; init; }
}
