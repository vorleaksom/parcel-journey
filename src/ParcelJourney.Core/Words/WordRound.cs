namespace ParcelJourney.Core.Words;

public class WordRound
{
    private int _index;

    public WordRound(IReadOnlyList<WordPuzzle> puzzles)
    {
        ArgumentOutOfRangeException.ThrowIfZero(puzzles.Count);

        Puzzles = puzzles;
    }

    public IReadOnlyList<WordPuzzle> Puzzles { get; }

    public WordPuzzle Current
    {
        get { return Puzzles[_index]; }
    }

    public int Number
    {
        get { return _index + 1; }
    }

    public int SolvedCount
    {
        get { return Puzzles.Count(puzzle => puzzle.IsSolved); }
    }

    public bool IsFinished { get; private set; }

    public bool IsPerfect
    {
        get { return SolvedCount == Puzzles.Count; }
    }

    public void MoveNext()
    {
        if (!Current.IsFinished)
        {
            throw new InvalidOperationException("Finish the word first.");
        }

        if (Number == Puzzles.Count)
        {
            IsFinished = true;
            return;
        }

        _index++;
    }
}
