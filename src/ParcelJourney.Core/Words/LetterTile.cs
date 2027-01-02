namespace ParcelJourney.Core.Words;

// Not a record, because two tiles with the same letter are still two tiles
public class LetterTile(char letter)
{
    public char Letter { get; } = letter;
}
