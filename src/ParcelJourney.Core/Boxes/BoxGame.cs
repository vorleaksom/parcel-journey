namespace ParcelJourney.Core.Boxes;

public class BoxGame
{
    private readonly HashSet<BoxParcel> _refused = [];

    public BoxGame(IReadOnlyList<BoxParcel> parcels, IReadOnlyList<ShippingBox> boxes)
    {
        Parcels = parcels;
        Boxes = boxes;
    }

    public IReadOnlyList<BoxParcel> Parcels { get; }

    public IReadOnlyList<ShippingBox> Boxes { get; }

    // The packed parcels that no box refused before
    public int Score
    {
        get { return Parcels.Count(parcel => IsPacked(parcel) && !_refused.Contains(parcel)); }
    }

    public bool IsFinished
    {
        get { return Parcels.All(IsPacked); }
    }

    public bool IsPacked(BoxParcel parcel)
    {
        return Boxes.Any(box => box.Parcels.Contains(parcel));
    }

    public BoxResult Pack(BoxParcel parcel, ShippingBox box)
    {
        if (IsPacked(parcel))
        {
            throw new InvalidOperationException("This parcel is already in a box.");
        }

        var result = box.Add(parcel);

        if (result != BoxResult.Packed)
        {
            _refused.Add(parcel);
        }

        return result;
    }

    public void TakeOut(BoxParcel parcel)
    {
        foreach (var box in Boxes)
        {
            box.Remove(parcel);
        }
    }
}
