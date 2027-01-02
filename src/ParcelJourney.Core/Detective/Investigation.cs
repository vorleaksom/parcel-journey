namespace ParcelJourney.Core.Detective;

public class Investigation
{
    public const int MaxPaws = 5;
    public const int AnswerCoins = 3;
    public const int HelpCoins = 3;

    private readonly CaseScan[] _mixedScans;
    private readonly List<ParcelCheck> _checks = [];
    private readonly List<ParcelFate> _wrongAnswers = [];

    public Investigation(DetectiveCase detectiveCase, Random random)
    {
        Case = detectiveCase;
        _mixedScans = detectiveCase.Scans.ToArray();
        random.Shuffle(_mixedScans);
    }

    public DetectiveCase Case { get; }

    public int PawsLeft { get; private set; } = MaxPaws;

    public bool IsLastScanFound { get; private set; }

    public bool IsSolved { get; private set; }

    public bool IsMissed { get; private set; }

    public HelpChoice? ChosenHelp { get; private set; }

    // In the order that the player did them
    public IReadOnlyList<ParcelCheck> Checks
    {
        get { return _checks; }
    }

    public IReadOnlyList<ParcelFate> WrongAnswers
    {
        get { return _wrongAnswers; }
    }

    // Mixed until the player finds the last one
    public IReadOnlyList<CaseScan> Scans
    {
        get { return IsLastScanFound ? Case.Scans : _mixedScans; }
    }

    public bool IsClosed
    {
        get { return IsMissed || ChosenHelp != null; }
    }

    // A real detective needs at least one clue
    public bool CanAnswer
    {
        get { return _checks.Count > 0 && !IsSolved && !IsMissed; }
    }

    public int Coins
    {
        get
        {
            if (!IsSolved)
            {
                return 0;
            }

            return AnswerCoins + PawsLeft + (ChosenHelp?.IsBest == true ? HelpCoins : 0);
        }
    }

    public bool FindLastScan(CaseScan scan)
    {
        IsLastScanFound = IsLastScanFound || scan == Case.Scans[^1];

        return IsLastScanFound;
    }

    public bool CanCheck(ParcelCheck check)
    {
        return IsLastScanFound && PawsLeft > 0 && !IsSolved && !IsMissed && !_checks.Contains(check);
    }

    public string Check(ParcelCheck check)
    {
        if (!CanCheck(check))
        {
            throw new InvalidOperationException("This check is not possible now.");
        }

        _checks.Add(check);
        PawsLeft--;

        return Case.Clues[check];
    }

    // A wrong answer costs one paw. Without paws, it is the last guess.
    public bool Answer(ParcelFate fate)
    {
        if (!CanAnswer)
        {
            throw new InvalidOperationException("Find a clue first.");
        }

        if (fate == Case.Fate)
        {
            IsSolved = true;

            return true;
        }

        _wrongAnswers.Add(fate);

        if (PawsLeft == 0)
        {
            IsMissed = true;
        }
        else
        {
            PawsLeft--;
        }

        return false;
    }

    public void Help(HelpChoice choice)
    {
        if (!IsSolved || IsClosed)
        {
            throw new InvalidOperationException("Find the parcel first.");
        }

        ChosenHelp = choice;
    }
}
