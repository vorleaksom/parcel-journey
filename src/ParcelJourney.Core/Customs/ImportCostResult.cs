namespace ParcelJourney.Core.Customs;

public record ImportCostResult(decimal CustomsValue, decimal Duty, decimal Tax)
{
    public decimal TotalToPay
    {
        get { return Duty + Tax; }
    }
}
