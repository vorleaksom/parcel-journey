namespace ParcelJourney.Core.Shop;

public static class CoinCalculator
{
    public const int CoinsPerStar = 5;
    public const int MinSurpriseCoins = 3;
    public const int MaxSurpriseCoins = 10;

    // The sorting belt and the flight give their own coins
    public static int GetReward(int stars, int gameCoins)
    {
        return stars * CoinsPerStar + gameCoins;
    }

    public static int PickSurpriseCoins(Random random)
    {
        return random.Next(MinSurpriseCoins, MaxSurpriseCoins + 1);
    }
}
