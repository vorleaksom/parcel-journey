namespace ParcelJourney.Core;

public static class BadgeCatalog
{
    public static readonly Badge PerfectDelivery = new("🎯", "Perfect Delivery", "Deliver a parcel without any delay.");

    public static readonly Badge SpeedyCourier = new("🚀", "Speedy Courier", "Deliver an Express parcel without any delay.");

    public static readonly Badge HappyCustomer = new("😻", "Happy Customer", "Get three stars.");

    public static readonly Badge CustomsExpert = new("🧢", "Customs Expert", "Get every answer right in the document checklist on the Learn page.");

    public static readonly Badge JourneyMaster = new("🗺️", "Journey Master", "Meet all eight problems. Some need headphones or careless packing.");

    public static readonly Badge ParcelDetective = new("🕵️", "Parcel Detective", "Solve the case of the missing parcel on the Detective page.");

    public static readonly IReadOnlyList<Badge> All = [PerfectDelivery, SpeedyCourier, HappyCustomer, CustomsExpert, JourneyMaster, ParcelDetective];
}
