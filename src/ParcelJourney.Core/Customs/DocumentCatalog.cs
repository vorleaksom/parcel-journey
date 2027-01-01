using static ParcelJourney.Core.Customs.DocumentNeed;

namespace ParcelJourney.Core.Customs;

public static class DocumentCatalog
{
    public static readonly ShippingDocument Invoice = new(
        "Commercial invoice",
        "Shows who sells, who buys, what the goods are and the price.",
        "Writing \"samples\" or \"goods\" instead of the real product name.");

    public static readonly ShippingDocument PackingList = new(
        "Packing list",
        "Shows what is in each box, with the quantity and the weight.",
        "The number of boxes is not the same as on the other documents.");

    public static readonly ShippingDocument AirWaybill = new(
        "Air waybill (AWB)",
        "The transport document for a shipment by air. Its number is also used for tracking.",
        "The receiver's address or phone number is missing.");

    public static readonly ShippingDocument Declaration = new(
        "Customs declaration",
        "Tells customs what enters or leaves the country, so duty and tax can be calculated.",
        "The value is lower than the price on the invoice.");

    public static readonly ShippingDocument Permit = new(
        "Permit or special notice",
        "Shows that controlled goods follow the rules for food, plants, medicine and similar products.",
        "Asking for it after the goods have arrived.");

    public static readonly ShippingDocument OriginCertificate = new(
        "Certificate of origin",
        "Shows the country where the goods were made.",
        "Writing the country that sent the goods instead of the country that made them.");

    public static readonly IReadOnlyList<DocumentScenario> Scenarios =
    [
        new DocumentScenario(
            "One cat toy",
            "An online shop in Phnom Penh sells one cotton cat toy to a customer in Tokyo. An express courier sends it by air.",
            [
                new DocumentAnswer(Invoice, Needed, "Customs needs the price and a clear description, even for one toy."),
                new DocumentAnswer(PackingList, Optional, "The invoice already describes one item in one box. But Japan Customs lists this document for imports, so ask the courier."),
                new DocumentAnswer(AirWaybill, Needed, "The courier transports the parcel by air."),
                new DocumentAnswer(Declaration, Needed, "The parcel enters another country. The courier usually sends the declaration for the customer."),
                new DocumentAnswer(Permit, NotNeeded, "A cotton cat toy is normally not a controlled product."),
                new DocumentAnswer(OriginCertificate, NotNeeded, "Nobody asks for a lower duty rate here.")
            ]),
        new DocumentScenario(
            "Five boxes of cat toys",
            "A pet shop in Tokyo orders 100 cotton cat toys from Phnom Penh. They travel by air in five boxes.",
            [
                new DocumentAnswer(Invoice, Needed, "It shows the type of toy, the quantity and the price."),
                new DocumentAnswer(PackingList, Needed, "With five boxes, customs and the pet shop must know what is in each one."),
                new DocumentAnswer(AirWaybill, Needed, "The toys travel by air. One air waybill can cover all five boxes."),
                new DocumentAnswer(Declaration, Needed, "Goods for a shop must be declared, like any other import."),
                new DocumentAnswer(Permit, NotNeeded, "Cotton cat toys are normally not controlled products."),
                new DocumentAnswer(OriginCertificate, NotNeeded, "The pet shop does not ask for a lower duty rate.")
            ]),
        new DocumentScenario(
            "Coffee for a café",
            "A café company in Tokyo buys 300 kg of roasted coffee from Cambodia by air. It will sell the coffee, and it asks for the lower duty rate for goods from Cambodia.",
            [
                new DocumentAnswer(Invoice, Needed, "It shows the type of coffee, the quantity and the price."),
                new DocumentAnswer(PackingList, Needed, "It shows how many bags there are and how much each one weighs."),
                new DocumentAnswer(AirWaybill, Needed, "The coffee travels by air."),
                new DocumentAnswer(Declaration, Needed, "The company must declare the coffee before customs can release it."),
                new DocumentAnswer(Permit, Needed, "In Japan, the importer must send a notice to the food safety authority before customs releases food that will be sold."),
                new DocumentAnswer(OriginCertificate, Needed, "The lower duty rate needs proof that the coffee comes from Cambodia.")
            ])
    ];
}
