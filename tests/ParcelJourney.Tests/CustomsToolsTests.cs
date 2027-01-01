using ParcelJourney.Core.Customs;

namespace ParcelJourney.Tests;

public class CustomsToolsTests
{
    [TestCase("Gift", DescriptionLevel.TooVague)]
    [TestCase("spare parts", DescriptionLevel.TooVague)]
    [TestCase("Some of my things!", DescriptionLevel.TooVague)]
    [TestCase("123", DescriptionLevel.TooVague)]
    [TestCase("Cat toy", DescriptionLevel.AlmostThere)]
    [TestCase("toy toy toy", DescriptionLevel.AlmostThere)]
    [TestCase("Wool cat toy", DescriptionLevel.Good)]
    [TestCase("Paper cookbook", DescriptionLevel.Good)]
    [TestCase("wireless headphones", DescriptionLevel.Good)]
    [TestCase("Men's knitted cotton sweater, gift", DescriptionLevel.Good)]
    [TestCase("Two steel springs for a woodworking machine", DescriptionLevel.Good)]
    public void Check_ReturnsTheRightLevel(string description, DescriptionLevel expected)
    {
        var result = DescriptionChecker.Check(description);

        Assert.That(result.Level, Is.EqualTo(expected));
    }

    [Test]
    public void Calculate_ChargesTaxOnTheDutyToo()
    {
        var result = ImportCostCalculator.Calculate(CreateRequest(includeShipping: true));

        Assert.That(result, Is.EqualTo(new ImportCostResult(11500m, 460m, 2392m)));
        Assert.That(result.TotalToPay, Is.EqualTo(2852m));
    }

    [Test]
    public void Calculate_WithoutShippingInTheCustomsValue_StillChargesTaxOnShipping()
    {
        var result = ImportCostCalculator.Calculate(CreateRequest(includeShipping: false));

        Assert.That(result, Is.EqualTo(new ImportCostResult(10000m, 400m, 2380m)));
    }

    [Test]
    public void Calculate_WithNegativeValue_Throws()
    {
        var request = new ImportCostRequest
        {
            GoodsValue = -1
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => ImportCostCalculator.Calculate(request));
    }

    private static ImportCostRequest CreateRequest(bool includeShipping)
    {
        return new ImportCostRequest
        {
            GoodsValue = 10000,
            ShippingCost = 1000,
            InsuranceCost = 500,
            DutyRate = 4,
            TaxRate = 20,
            IncludeShipping = includeShipping
        };
    }
}
