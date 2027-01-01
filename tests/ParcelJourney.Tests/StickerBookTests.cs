using ParcelJourney.Core;
using ParcelJourney.Core.Destinations;
using ParcelJourney.Core.Surprises;

namespace ParcelJourney.Tests;

public class StickerBookTests
{
    [Test]
    public void PickNext_GivesEveryStickerOnceAndStillWorksWhenTheBookIsFull()
    {
        var book = new StickerBook(["", "Old sticker"]);
        var random = new Random(1);

        foreach (var city in DestinationCatalog.All)
        {
            while (StickerCatalog.All.Any(sticker => !book.Has(sticker) && (sticker.City == null || sticker.City == city)))
            {
                Assert.That(book.IsFull, Is.False);
                Assert.That(book.Add(book.PickNext(random, city)), Is.True);
            }
        }

        Assert.Multiple(() =>
        {
            Assert.That(book.FoundNames, Is.EquivalentTo(StickerCatalog.All.Select(sticker => sticker.Name)));
            Assert.That(book.IsFull, Is.True);
            Assert.That(book.Add(book.PickNext(random, DestinationCatalog.Tokyo)), Is.False);
        });
    }

    [Test]
    public void Catalog_HasDifferentNamesAndASurpriseForEveryStep()
    {
        Assert.Multiple(() =>
        {
            Assert.That(StickerCatalog.All.Select(sticker => sticker.Name), Is.Unique);
            Assert.That(StickerCatalog.All.Select(sticker => sticker.Step).Distinct(), Is.EquivalentTo(Enum.GetValues<JourneyStep>()));
        });
    }
}
