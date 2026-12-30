namespace ParcelJourney.Core;

public class DeliveryService
{
    public static readonly DeliveryService Standard = new()
    {
        Name = "Standard",
        Price = 8,
        DelayPenalty = 10,
        DaysPerStep = new Dictionary<JourneyStep, int>
        {
            [JourneyStep.PickedUp] = 1,
            [JourneyStep.ExportHub] = 1,
            [JourneyStep.Flight] = 2,
            [JourneyStep.Customs] = 1,
            [JourneyStep.Delivery] = 1
        }
    };

    public static readonly DeliveryService Express = new()
    {
        Name = "Express",
        Price = 25,
        DelayPenalty = 15,
        DaysPerStep = new Dictionary<JourneyStep, int>
        {
            [JourneyStep.ExportHub] = 1,
            [JourneyStep.Flight] = 1,
            [JourneyStep.Delivery] = 1
        }
    };

    public required string Name { get; init; }

    public required int Price { get; init; }

    // Happiness lost for each day of delay
    public required int DelayPenalty { get; init; }

    public required IReadOnlyDictionary<JourneyStep, int> DaysPerStep { get; init; }

    public int PromisedDays
    {
        get { return DaysPerStep.Values.Sum(); }
    }
}
