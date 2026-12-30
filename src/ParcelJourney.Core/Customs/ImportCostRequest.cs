namespace ParcelJourney.Core.Customs;

public class ImportCostRequest
{
    public decimal GoodsValue { get; init; }

    public decimal ShippingCost { get; init; }

    public decimal DutyRate { get; init; }

    public decimal TaxRate { get; init; }

    // Most countries add shipping to the customs value, but some do not
    public bool IncludeShipping { get; init; } = true;
}
