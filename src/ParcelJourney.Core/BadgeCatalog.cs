namespace ParcelJourney.Core;

// Harder badges give more coins
public static class BadgeCatalog
{
    public static readonly Badge PerfectDelivery = new("🎯", "Perfect Delivery", "Deliver a parcel without any delay.", 10);

    public static readonly Badge SpeedyCourier = new("🚀", "Speedy Courier", "Deliver an Express parcel without any delay.", 12);

    public static readonly Badge HappyCustomer = new("😻", "Happy Customer", "Get three stars.", 8);

    public static readonly Badge CustomsExpert = new("🧢", "Customs Expert", "Get every answer right in the document checklist on the Learn page.", 15);

    public static readonly Badge JourneyMaster = new("🗺️", "Journey Master", "Meet all ten problems. Some need headphones, careless packing or a new city.", 40);

    public static readonly Badge ParcelDetective = new("🕵️", "Parcel Detective", "Solve a case on the Detective page.", 20);

    public static readonly IReadOnlyList<Badge> All = [PerfectDelivery, SpeedyCourier, HappyCustomer, CustomsExpert, JourneyMaster, ParcelDetective];
}
