using Microsoft.JSInterop;
using ParcelJourney.Core;
using ParcelJourney.Core.Customs;
using ParcelJourney.Core.Destinations;
using ParcelJourney.Core.Detective;
using ParcelJourney.Core.Shop;
using ParcelJourney.Core.Surprises;
using ParcelJourney.Core.Words;

namespace ParcelJourney.Web;

// Keeps the badges, the coins, the shop items, the stickers and the map in the visitor's own browser.
// Every change reads the saved values first, because the game can be open in more than one tab.
public class ProgressStore
{
    private const string BadgesKey = "parcel-journey-badges";
    private const string ProblemsKey = "parcel-journey-problems";
    private const string SolvedCasesKey = "parcel-journey-cases";
    private const string WordsKey = "parcel-journey-words";
    private const string CoinsKey = "parcel-journey-coins";
    private const string OwnedItemsKey = "parcel-journey-items";
    private const string UsedItemsKey = "parcel-journey-used-items";
    private const string StickersKey = "parcel-journey-stickers";
    private const string CitiesKey = "parcel-journey-cities";
    private const string HubGameKey = "parcel-journey-hub-game";

    private readonly IJSInProcessRuntime _js;
    private readonly PlayerProgress _progress = new([], []);
    private readonly Wardrobe _wardrobe = new(0, [], []);
    private readonly StickerBook _stickerBook = new([]);
    private readonly TravelMap _travelMap = new([]);
    private readonly HubTurns _hubTurns = new();

    public ProgressStore(IJSRuntime js)
    {
        _js = (IJSInProcessRuntime)js;
    }

    // Also runs when another tab saves something
    public event Action? Changed;

    public async Task WatchOtherTabsAsync()
    {
        try
        {
            var module = await _js.InvokeAsync<IJSObjectReference>("import", "./js/storage.js");
            await module.InvokeVoidAsync("watch", DotNetObjectReference.Create(this));
        }
        catch (JSException)
        {
            // The game also works without the other tabs
        }
    }

    [JSInvokable]
    public void Reload()
    {
        LoadProgress();
        LoadWardrobe();
        LoadStickerBook();
        LoadTravelMap();
        Changed?.Invoke();
    }

    public PlayerProgress LoadProgress()
    {
        if (TryRead(BadgesKey, out var badges) && TryRead(ProblemsKey, out var problems) && TryRead(SolvedCasesKey, out var cases) && TryRead(WordsKey, out var words))
        {
            _progress.Restore(badges, problems, cases, words);
        }

        return _progress;
    }

    public Wardrobe LoadWardrobe()
    {
        if (TryRead(CoinsKey, out var savedCoins) && TryRead(OwnedItemsKey, out var owned) && TryRead(UsedItemsKey, out var used))
        {
            _ = int.TryParse(savedCoins.FirstOrDefault(), out var coins);
            _wardrobe.Restore(coins, owned, used);
        }

        if (LoadStickerBook().IsFull)
        {
            _wardrobe.Unlock(ShopCatalog.GoldenSuit);
        }

        return _wardrobe;
    }

    public StickerBook LoadStickerBook()
    {
        if (TryRead(StickersKey, out var stickers))
        {
            _stickerBook.Restore(stickers);
        }

        return _stickerBook;
    }

    public TravelMap LoadTravelMap()
    {
        if (TryRead(CitiesKey, out var cities))
        {
            _travelMap.Restore(cities);
        }

        return _travelMap;
    }

    // Returns true when the packing game is next at the export hub, and false for the belt
    public bool TakeBoxTurn(Destination destination)
    {
        if (TryRead(HubGameKey, out var switchedCities))
        {
            _hubTurns.Restore(switchedCities);
        }

        var isBoxTurn = _hubTurns.TakeBoxTurn(destination);
        Write(HubGameKey, _hubTurns.SwitchedCities);

        return isBoxTurn;
    }

    public JourneyReward AddJourney(Journey journey, int gameCoins)
    {
        var newBadges = LoadProgress().AddJourney(journey);
        SaveProgress();

        var openedCity = LoadTravelMap().Add(journey);
        Write(CitiesKey, _travelMap.SavedStars);

        var coins = LoadWardrobe().AddReward(journey, gameCoins);
        _wardrobe.AddCoins(newBadges.Sum(badge => badge.Coins));
        SaveWardrobe();

        return new JourneyReward(newBadges, coins, openedCity);
    }

    public IReadOnlyList<Badge> AddChecklist(DocumentChecklist checklist)
    {
        var newBadges = LoadProgress().AddChecklist(checklist);
        SaveProgress();
        AddCoins(newBadges.Sum(badge => badge.Coins));

        return newBadges;
    }

    public CaseReward AddCase(Investigation investigation)
    {
        var coins = LoadProgress().HasSolved(investigation.Case) ? 0 : investigation.Case.Coins;
        var newBadges = _progress.AddCase(investigation);
        SaveProgress();
        AddCoins(coins + newBadges.Sum(badge => badge.Coins));

        return new CaseReward(newBadges, coins);
    }

    // Returns the coins, or 0 when the player found this word before
    public int AddWord(WordPuzzle puzzle)
    {
        var coins = LoadProgress().AddWord(puzzle);
        SaveProgress();
        AddCoins(coins);

        return coins;
    }

    public IReadOnlyList<Badge> AddWordRound(WordRound round)
    {
        var newBadges = LoadProgress().AddWordRound(round);
        SaveProgress();
        AddCoins(newBadges.Sum(badge => badge.Coins));

        return newBadges;
    }

    public void AddSticker(Sticker sticker, int coins)
    {
        LoadStickerBook().Add(sticker);
        Write(StickersKey, _stickerBook.FoundNames);
        AddCoins(coins);
    }

    // Returns false when another tab bought the item or spent the coins first
    public bool Buy(ShopItem item)
    {
        var wardrobe = LoadWardrobe();
        var canBuy = wardrobe.CanBuy(item);

        if (canBuy)
        {
            wardrobe.Buy(item);
            SaveWardrobe();
        }

        return canBuy;
    }

    public void Use(ShopItem item)
    {
        LoadWardrobe().Use(item);
        SaveWardrobe();
    }

    public void StopUsing(ShopItem item)
    {
        LoadWardrobe().StopUsing(item);
        SaveWardrobe();
    }

    private void AddCoins(int coins)
    {
        LoadWardrobe().AddCoins(coins);
        SaveWardrobe();
    }

    private void SaveProgress()
    {
        Write(BadgesKey, _progress.BadgeNames);
        Write(ProblemsKey, _progress.ProblemTitles);
        Write(SolvedCasesKey, _progress.SolvedCaseTitles);
        Write(WordsKey, _progress.SolvedWords);
    }

    private void SaveWardrobe()
    {
        Write(CoinsKey, [_wardrobe.Coins.ToString()]);
        Write(OwnedItemsKey, _wardrobe.OwnedNames);
        Write(UsedItemsKey, _wardrobe.UsedNames);
        Changed?.Invoke();
    }

    private bool TryRead(string key, out string[] values)
    {
        try
        {
            values = _js.Invoke<string?>("localStorage.getItem", key)?.Split('\n') ?? [];

            return true;
        }
        catch (JSException)
        {
            // Some browsers block saving, so everything lasts until the page closes
            values = [];

            return false;
        }
    }

    private void Write(string key, IEnumerable<string> values)
    {
        try
        {
            _js.InvokeVoid("localStorage.setItem", key, string.Join('\n', values));
        }
        catch (JSException)
        {
            // See TryRead
        }
    }
}
