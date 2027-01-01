using ParcelJourney.Core;
using ParcelJourney.Core.Shop;

namespace ParcelJourney.Web;

// The layout shows the achievements one by one, on every page
public class AchievementFeed
{
    private readonly Queue<Badge> _badges = new();
    private ShopItem? _prize;

    public event Action? Added;

    public void Add(IReadOnlyList<Badge> badges, ShopItem? prize = null)
    {
        foreach (var badge in badges)
        {
            _badges.Enqueue(badge);
        }

        _prize = prize ?? _prize;

        if (_prize != null || _badges.Count > 0)
        {
            Added?.Invoke();
        }
    }

    public ShopItem? TakePrize()
    {
        var prize = _prize;
        _prize = null;

        return prize;
    }

    public Badge? TakeBadge()
    {
        return _badges.TryDequeue(out var badge) ? badge : null;
    }
}
