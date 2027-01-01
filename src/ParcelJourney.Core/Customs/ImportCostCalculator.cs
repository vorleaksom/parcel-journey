namespace ParcelJourney.Core.Customs;

public static class ImportCostCalculator
{
    public static ImportCostResult Calculate(ImportCostRequest request)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(request.GoodsValue);
        ArgumentOutOfRangeException.ThrowIfNegative(request.ShippingCost);
        ArgumentOutOfRangeException.ThrowIfNegative(request.InsuranceCost);
        ArgumentOutOfRangeException.ThrowIfNegative(request.DutyRate);
        ArgumentOutOfRangeException.ThrowIfNegative(request.TaxRate);

        var fullValue = request.GoodsValue + request.ShippingCost + request.InsuranceCost;
        var customsValue = request.IncludeShipping ? fullValue : request.GoodsValue;
        var duty = GetPercent(customsValue, request.DutyRate);

        // The tax is also charged on the duty, and on shipping when the customs value leaves it out
        var tax = GetPercent(fullValue + duty, request.TaxRate);

        return new ImportCostResult(customsValue, duty, tax);
    }

    private static decimal GetPercent(decimal amount, decimal rate)
    {
        return Math.Round(amount * rate / 100, 2, MidpointRounding.AwayFromZero);
    }
}
