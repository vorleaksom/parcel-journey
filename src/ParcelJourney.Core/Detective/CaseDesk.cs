namespace ParcelJourney.Core.Detective;

public class CaseDesk
{
    private readonly Random _random;
    private readonly List<Investigation> _waiting = [];

    public CaseDesk(Random random, IReadOnlyCollection<string> solvedTitles)
    {
        _random = random;
        Current = TakeNext(solvedTitles);
    }

    public Investigation Current { get; private set; }

    // The skipped cases, with the clues and the paws that the player left there
    public IReadOnlyList<Investigation> Waiting
    {
        get { return _waiting; }
    }

    public bool CanSkip
    {
        get { return !Current.IsSolved && !Current.IsClosed; }
    }

    public void OpenNext(IReadOnlyCollection<string> solvedTitles)
    {
        if (!Current.IsClosed)
        {
            throw new InvalidOperationException("Close this case or skip it first.");
        }

        Current = TakeNext(solvedTitles);
    }

    public void Skip(IReadOnlyCollection<string> solvedTitles)
    {
        if (!CanSkip)
        {
            throw new InvalidOperationException("This case cannot wait.");
        }

        var skipped = Current;
        Current = TakeNext(solvedTitles);
        _waiting.Add(skipped);
    }

    public void Return(Investigation investigation)
    {
        if (!_waiting.Remove(investigation))
        {
            throw new InvalidOperationException("This case is not waiting.");
        }

        if (!Current.IsClosed)
        {
            _waiting.Add(Current);
        }

        Current = investigation;
    }

    // New cases first, then the unsolved ones that wait, and then the old ones
    private Investigation TakeNext(IReadOnlyCollection<string> solvedTitles)
    {
        // The first case of a player has no current case
        var others = CaseCatalog.All.Where(item => item != Current?.Case && _waiting.All(waiting => waiting.Case != item)).ToArray();
        var unsolved = others.Where(item => !solvedTitles.Contains(item.Title)).ToArray();

        if (unsolved.Length > 0)
        {
            return Open(unsolved);
        }

        var waiting = _waiting.Find(item => !solvedTitles.Contains(item.Case.Title));

        if (waiting == null && others.Length > 0)
        {
            return Open(others);
        }

        waiting ??= _waiting[0];
        _waiting.Remove(waiting);

        return waiting;
    }

    private Investigation Open(DetectiveCase[] cases)
    {
        return new Investigation(_random.GetItems(cases, 1)[0], _random);
    }
}
