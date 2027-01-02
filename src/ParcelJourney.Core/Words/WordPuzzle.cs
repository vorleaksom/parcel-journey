namespace ParcelJourney.Core.Words;

public class WordPuzzle
{
    public const int MaxTries = 3;
    public const int ExtraLetters = 3;

    private readonly LetterTile?[] _places;

    public WordPuzzle(SecretWord word, Random random)
    {
        Word = word;
        _places = new LetterTile?[word.Letters.Length];

        var extra = Enumerable.Range('A', 26).Select(letter => (char)letter).Where(letter => !word.Letters.Contains(letter)).ToArray();
        random.Shuffle(extra);

        var tiles = word.Letters.Concat(extra.Take(ExtraLetters)).Select(letter => new LetterTile(letter)).ToArray();
        random.Shuffle(tiles);
        Tiles = tiles;
    }

    public SecretWord Word { get; }

    public IReadOnlyList<LetterTile> Tiles { get; }

    public IReadOnlyList<LetterTile?> Places
    {
        get { return _places; }
    }

    public int Misses { get; private set; }

    public bool IsSolved { get; private set; }

    public bool IsMissed
    {
        get { return Misses == MaxTries; }
    }

    public bool IsFinished
    {
        get { return IsSolved || IsMissed; }
    }

    public bool IsFull
    {
        get { return !_places.Contains(null); }
    }

    public int Coins
    {
        get { return IsSolved ? MaxTries - Misses : 0; }
    }

    public bool IsPlaced(LetterTile tile)
    {
        return _places.Contains(tile);
    }

    // Each miss gives the next letter, and that letter stays in its place
    public bool IsGiven(int place)
    {
        return place < Misses;
    }

    public bool Place(LetterTile tile)
    {
        var place = Array.IndexOf(_places, null);

        if (IsFinished || place < 0 || IsPlaced(tile))
        {
            return false;
        }

        _places[place] = tile;

        return true;
    }

    public bool TakeOut(int place)
    {
        if (IsFinished || IsGiven(place) || _places[place] == null)
        {
            return false;
        }

        _places[place] = null;

        return true;
    }

    public bool TakeOutLast()
    {
        return TakeOut(Math.Max(Array.FindLastIndex(_places, tile => tile != null), 0));
    }

    public bool Check()
    {
        if (IsFinished || !IsFull)
        {
            throw new InvalidOperationException("The word is not ready to check.");
        }

        IsSolved = _places.Select(tile => tile!.Letter).SequenceEqual(Word.Letters);

        if (!IsSolved)
        {
            Miss();
        }

        return IsSolved;
    }

    // Costs one try, the same as a wrong word
    public void AskForLetter()
    {
        if (IsFinished)
        {
            throw new InvalidOperationException("This word is already finished.");
        }

        Miss();
    }

    private void Miss()
    {
        Misses++;
        Array.Clear(_places);

        // After the last try, the whole word is shown
        var givenCount = IsMissed ? _places.Length : Misses;

        for (var place = 0; place < givenCount; place++)
        {
            _places[place] = Tiles.First(tile => tile.Letter == Word.Letters[place] && !IsPlaced(tile));
        }
    }
}
