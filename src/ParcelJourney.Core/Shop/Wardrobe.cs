namespace ParcelJourney.Core.Shop;

public class Wardrobe
{
    private readonly HashSet<ShopItem> _owned = [];
    private readonly Dictionary<ShopPlace, ShopItem> _used = [];

    public Wardrobe(int coins, IEnumerable<string> ownedNames, IEnumerable<string> usedNames)
    {
        Restore(coins, ownedNames, usedNames);
    }

    public void Restore(int coins, IEnumerable<string> ownedNames, IEnumerable<string> usedNames)
    {
        _owned.Clear();
        _used.Clear();

        // Old or damaged saved data can hold wrong values
        Coins = Math.Max(coins, 0);
        _owned.UnionWith(ShopCatalog.All.Where(item => ownedNames.Contains(item.Name)));

        foreach (var item in ShopCatalog.All.Where(item => Owns(item) && usedNames.Contains(item.Name)))
        {
            _used[item.Place] = item;
        }
    }

    public int Coins { get; private set; }

    // Only what the player bought, because everybody has the free items
    public IEnumerable<string> OwnedNames
    {
        get { return _owned.Select(item => item.Name); }
    }

    public IEnumerable<string> UsedNames
    {
        get { return _used.Values.Select(item => item.Name); }
    }

    public bool Owns(ShopItem item)
    {
        return item.IsFree || _owned.Contains(item);
    }

    public bool IsUsed(ShopItem item)
    {
        return GetUsed(item.Place) == item;
    }

    public ShopItem? GetUsed(ShopPlace place)
    {
        return _used.GetValueOrDefault(place);
    }

    public int AddReward(Journey journey, int gameCoins)
    {
        if (journey.Status != JourneyStatus.Delivered)
        {
            throw new InvalidOperationException("The parcel is not delivered yet.");
        }

        var reward = CoinCalculator.GetReward(journey.Stars, gameCoins);
        Coins += reward;

        return reward;
    }

    public void AddCoins(int coins)
    {
        Coins += coins;
    }

    // The cat also puts on a new prize at once
    public void Unlock(ShopItem prize)
    {
        if (_owned.Add(prize))
        {
            Use(prize);
        }
    }

    public bool CanBuy(ShopItem item)
    {
        return !item.IsPrize && !Owns(item) && item.Price <= Coins;
    }

    // The cat uses a new item at once
    public void Buy(ShopItem item)
    {
        if (Owns(item))
        {
            throw new InvalidOperationException($"The cat already has the {item.Name}.");
        }

        if (item.IsPrize)
        {
            throw new InvalidOperationException($"Coins cannot buy the {item.Name}.");
        }

        if (item.Price > Coins)
        {
            throw new InvalidOperationException($"There are not enough coins for the {item.Name}.");
        }

        Coins -= item.Price;
        _owned.Add(item);
        Use(item);
    }

    public void Use(ShopItem item)
    {
        if (!Owns(item))
        {
            throw new InvalidOperationException($"The cat does not have the {item.Name}.");
        }

        _used[item.Place] = item;
    }

    public void StopUsing(ShopItem item)
    {
        if (IsUsed(item))
        {
            _used.Remove(item.Place);
        }
    }
}
