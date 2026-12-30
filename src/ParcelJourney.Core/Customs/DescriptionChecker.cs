namespace ParcelJourney.Core.Customs;

public static class DescriptionChecker
{
    private const int EnoughSpecificWords = 3;

    // Words that do not say what the goods are when they stand alone
    private static readonly HashSet<string> VagueWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "accessories", "accessory", "article", "articles", "box", "cargo", "clothes", "clothing", "effects",
        "electronics", "equipment", "garment", "garments", "general", "gift", "gifts", "goods", "item", "items",
        "merchandise", "miscellaneous", "other", "package", "parcel", "part", "parts", "personal", "present",
        "presents", "product", "products", "sample", "samples", "souvenir", "souvenirs", "spare", "stuff",
        "textile", "textiles", "thing", "things", "various"
    };

    private static readonly HashSet<string> SmallWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "a", "an", "and", "for", "from", "in", "my", "new", "of", "or", "some", "the", "to", "with"
    };

    private static readonly HashSet<string> Materials = new(StringComparer.OrdinalIgnoreCase)
    {
        "aluminium", "aluminum", "bamboo", "ceramic", "cotton", "glass", "gold", "leather", "linen", "metal",
        "paper", "plastic", "polyester", "rubber", "silicone", "silk", "silver", "steel", "wood", "wooden", "wool"
    };

    // Two words can be enough when they name the exact product
    private static readonly HashSet<string> ClearDescriptions = new(StringComparer.OrdinalIgnoreCase)
    {
        "paper cookbook", "wireless headphones"
    };

    public static DescriptionResult Check(string description)
    {
        var words = GetWords(description);
        var specificWords = words.Where(word => !VagueWords.Contains(word)).ToList();

        if (specificWords.Count == 0)
        {
            return new DescriptionResult(
                DescriptionLevel.TooVague,
                "This does not say what the goods are. Name the exact product, for example \"wool cat toy\".");
        }

        var isClear = specificWords.Count >= EnoughSpecificWords
            || ClearDescriptions.Contains(string.Join(' ', words));

        if (isClear)
        {
            return new DescriptionResult(
                DescriptionLevel.Good,
                "Good details. Make sure they say exactly what the product is.");
        }

        var hasMaterial = specificWords.Any(Materials.Contains);
        var advice = hasMaterial
            ? "Good start. Add the type of product or what it is used for."
            : "Good start. Add the material and what it is used for.";

        return new DescriptionResult(DescriptionLevel.AlmostThere, advice);
    }

    private static List<string> GetWords(string description)
    {
        var letters = description.Select(letter => char.IsLetter(letter) || letter == '\'' ? letter : ' ').ToArray();

        return new string(letters)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(word => !SmallWords.Contains(word))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
