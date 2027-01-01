using ParcelJourney.Core.Destinations;
using ParcelJourney.Core.Sorting;

namespace ParcelJourney.Core.Boxes;

public static class BoxCatalog
{
    public const int ParcelCount = 8;

    // Each line fills two boxes, so every game has a solution
    private static readonly int[][][] TwoBoxes =
    [
        [[5, 3, 2], [6, 4]],
        [[4, 3, 2], [7, 3]],
        [[4, 4, 2], [6, 3]],
        [[3, 3, 3], [6, 4]],
        [[4, 3, 3], [8, 2]],
        [[5, 3, 2], [7, 2]]
    ];

    private static readonly int[][] OneBox = [[4, 3, 2], [5, 3, 2], [4, 4, 2], [3, 3, 2]];

    // Two boxes go to the player's country and one to another country
    public static BoxGame CreateGame(Random random, Destination destination)
    {
        var country = destination.Country;
        var others = SortingCatalog.Countries.Where(other => other != country).ToArray();
        var otherCountry = others[random.Next(others.Length)];

        var weights = TwoBoxes[random.Next(TwoBoxes.Length)].SelectMany(box => box).ToArray();
        var otherWeights = OneBox[random.Next(OneBox.Length)];
        string[] cities = [destination.City, .. PickCities(random, country).Where(city => city != destination.City)];

        // The player's parcel comes first, so its weight must be random
        random.Shuffle(weights);

        BoxParcel[] parcels =
        [
            .. weights.Zip(cities, (weight, city) => new BoxParcel(city, country, weight)
            {
                IsYours = city == destination.City
            }),
            .. otherWeights.Zip(PickCities(random, otherCountry), (weight, city) => new BoxParcel(city, otherCountry, weight))
        ];
        random.Shuffle(parcels);

        return new BoxGame(parcels, [new ShippingBox(country), new ShippingBox(country), new ShippingBox(otherCountry)]);
    }

    private static string[] PickCities(Random random, Country country)
    {
        var cities = SortingCatalog.Parcels.Where(parcel => parcel.Country == country).Select(parcel => parcel.City).ToArray();
        random.Shuffle(cities);

        return cities;
    }
}
