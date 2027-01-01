namespace ParcelJourney.Core.Shop;

public static class ShopCatalog
{
    public static readonly ShopItem BellCollar = new("Bell collar", ShopPlace.Neck, 0, "Now everyone hears me coming. Even the fish.");

    public static readonly ShopItem Flower = new("Flower", ShopPlace.Head, 0, "A flower! I will try not to eat it.");

    public static readonly ShopItem BlueCap = new("Blue cap", ShopPlace.Head, 0, "A courier cap! Now I look like I know the way.");

    public static readonly ShopItem BowTie = new("Bow tie", ShopPlace.Neck, 20, "A very serious courier. Very serious.");

    public static readonly ShopItem Beanie = new("Wool beanie", ShopPlace.Head, 20, "So warm! The plane can be cold.");

    public static readonly ShopItem Krama = new("Krama", ShopPlace.Neck, 25, "A krama, the scarf from Cambodia. A piece of home for the trip!");

    public static readonly ShopItem Glasses = new("Round glasses", ShopPlace.Face, 25, "Now I can read the small letters on the customs form.");

    public static readonly ShopItem RedVan = new("Red van", ShopPlace.Van, 30, "Red is faster. Everyone knows that.");

    public static readonly ShopItem FlowerVan = new("Flower van", ShopPlace.Van, 45, "Now the bees follow me too.");

    public static readonly ShopItem PilotHat = new("Pilot hat", ShopPlace.Head, 50, "This is your captain speaking. Snacks first, then we fly.");

    public static readonly ShopItem Crown = new("Crown", ShopPlace.Head, 60, "Finally, you understand who is the boss.");

    public static readonly ShopItem Cape = new("Superhero cape", ShopPlace.Neck, 80, "No parcel is too heavy! Well, maybe the heavy ones.");

    // The prize for a full sticker book
    public static readonly ShopItem GoldenSuit = new("Golden courier suit", ShopPlace.Body, 0, "Look at me, I shine! Please, no photos. OK, one photo.", IsPrize: true);

    public static readonly IReadOnlyList<ShopItem> All = [BellCollar, Flower, BlueCap, BowTie, Beanie, Krama, Glasses, RedVan, FlowerVan, PilotHat, Crown, Cape, GoldenSuit];
}
