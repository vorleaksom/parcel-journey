using ParcelJourney.Core.Destinations;

namespace ParcelJourney.Core.Surprises;

public class StickerBook
{
    private readonly HashSet<string> _foundNames = [];

    public StickerBook(IEnumerable<string> foundNames)
    {
        Restore(foundNames);
    }

    public void Restore(IEnumerable<string> foundNames)
    {
        _foundNames.Clear();

        // Old or damaged saved data can hold names that no longer exist
        _foundNames.UnionWith(foundNames.Intersect(StickerCatalog.All.Select(sticker => sticker.Name)));
    }

    public IReadOnlyCollection<string> FoundNames
    {
        get { return _foundNames; }
    }

    public bool IsFull
    {
        get { return _foundNames.Count == StickerCatalog.All.Count; }
    }

    public bool Has(Sticker sticker)
    {
        return _foundNames.Contains(sticker.Name);
    }

    // New stickers come first, so every box helps until the book has all that this journey can give
    public Sticker PickNext(Random random, Destination destination)
    {
        var possible = StickerCatalog.All.Where(sticker => sticker.City == null || sticker.City == destination).ToList();
        var missing = possible.Where(sticker => !Has(sticker)).ToList();
        var choices = missing.Count > 0 ? missing : possible;

        return choices[random.Next(choices.Count)];
    }

    // Returns true when the sticker is new for the player
    public bool Add(Sticker sticker)
    {
        return _foundNames.Add(sticker.Name);
    }
}
