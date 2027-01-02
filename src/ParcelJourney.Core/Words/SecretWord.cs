namespace ParcelJourney.Core.Words;

// The cat says the comment when the word is found
public record SecretWord(string Text, string Definition, string Comment)
{
    public string Letters
    {
        get { return Text.Replace(" ", ""); }
    }
}
