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

        var customsValue = request.IncludeShipping
            ? request.GoodsValue + request.ShippingCost + request.InsuranceCost
            : request.GoodsValue;
        var duty = GetPercent(customsValue, request.DutyRate);

        // The tax is also charged on the duty
        var tax = GetPercent(customsValue + duty, request.TaxRate);

        return new ImportCostResult(customsValue, duty, tax);
    }

    private static decimal GetPercent(decimal amount, decimal rate)
    {
        return Math.Round(amount * rate / 100, 2, MidpointRounding.AwayFromZero);
    }
}
