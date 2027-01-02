namespace ParcelJourney.Core.Shop;

// The cat uses one item for each place
public enum ShopPlace
{
    Head,
    Face,
    Neck,
    Body,
    Van
}

// Coins cannot buy a prize
public record ShopItem(string Name, ShopPlace Place, int Price, string Comment, bool IsPrize = false)
{
    private const int FancyPrice = 220;

    public bool IsFree
    {
        get { return Price == 0 && !IsPrize; }
    }

    public bool IsFancy
    {
        get { return Price >= FancyPrice; }
    }
}
