using ParcelJourney.Core.Sorting;

namespace ParcelJourney.Core.Boxes;

// All the parcels in a box go to the same country
public class ShippingBox
{
    public const int MaxWeight = 10;

    private readonly List<BoxParcel> _parcels = [];

    public ShippingBox(Country country)
    {
        Country = country;
    }

    public Country Country { get; }

    public IReadOnlyList<BoxParcel> Parcels
    {
        get { return _parcels; }
    }

    public int Weight
    {
        get { return _parcels.Sum(parcel => parcel.Weight); }
    }

    public BoxResult Add(BoxParcel parcel)
    {
        if (parcel.Country != Country)
        {
            return BoxResult.WrongCountry;
        }

        if (Weight + parcel.Weight > MaxWeight)
        {
            return BoxResult.TooHeavy;
        }

        _parcels.Add(parcel);

        return BoxResult.Packed;
    }

    public void Remove(BoxParcel parcel)
    {
        _parcels.Remove(parcel);
    }
}
