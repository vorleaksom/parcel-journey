namespace ParcelJourney.Core.Sorting;

public class SortingGame
{
    private readonly IReadOnlyList<SortingParcel> _parcels;
    private int _index;

    public SortingGame(IReadOnlyList<SortingParcel> parcels)
    {
        _parcels = parcels;
    }

    public int Number
    {
        get { return _index + 1; }
    }

    public int Total
    {
        get { return _parcels.Count; }
    }

    public int Score { get; private set; }

    public bool IsFinished
    {
        get { return _index >= _parcels.Count; }
    }

    public SortingParcel CurrentParcel
    {
        get { return _parcels[_index]; }
    }

    // Empty while the current parcel is still on the belt
    public SortingResult? Result { get; private set; }

    public void Sort(Country country)
    {
        var isRight = country == CurrentParcel.Country;

        SetResult(isRight ? SortingResult.Right : SortingResult.Wrong);

        if (isRight)
        {
            Score++;
        }
    }

    public void Miss()
    {
        SetResult(SortingResult.Missed);
    }

    public void MoveNext()
    {
        if (Result == null)
        {
            throw new InvalidOperationException("The current parcel is still on the belt.");
        }

        Result = null;
        _index++;
    }

    private void SetResult(SortingResult result)
    {
        if (Result != null)
        {
            throw new InvalidOperationException("This parcel already left the belt.");
        }

        Result = result;
    }
}
