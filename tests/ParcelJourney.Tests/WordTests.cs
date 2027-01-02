using ParcelJourney.Core;
using ParcelJourney.Core.Words;

namespace ParcelJourney.Tests;

public class WordTests
{
    private static readonly SecretWord Hub = new("HUB", "", "");

    [TestCase(0, 3)]
    [TestCase(1, 2)]
    [TestCase(2, 1)]
    public void Check_RightWord_GivesFewerCoinsAfterEachMiss(int misses, int coins)
    {
        var puzzle = new WordPuzzle(Hub, new Random(1));

        for (var miss = 0; miss < misses; miss++)
        {
            puzzle.AskForLetter();
        }

        Fill(puzzle, Hub.Letters);

        Assert.Multiple(() =>
        {
            Assert.That(puzzle.Check(), Is.True);
            Assert.That(puzzle.Coins, Is.EqualTo(coins));
        });
    }

    [Test]
    public void Check_WrongWord_KeepsOnlyTheGivenLetterAndItCannotBeTakenOut()
    {
        var puzzle = new WordPuzzle(Hub, new Random(1));
        Fill(puzzle, "BUH");

        var isRight = puzzle.Check();

        Assert.Multiple(() =>
        {
            Assert.That(isRight, Is.False);
            Assert.That(GetText(puzzle), Is.EqualTo("H__"));
            Assert.That(puzzle.TakeOutLast(), Is.False);
        });
    }

    [Test]
    public void ThirdMiss_ShowsTheWordWithoutCoins()
    {
        var puzzle = new WordPuzzle(new SecretWord("LAST MILE", "", ""), new Random(1));

        puzzle.AskForLetter();
        puzzle.AskForLetter();
        puzzle.AskForLetter();

        Assert.Multiple(() =>
        {
            Assert.That(puzzle.IsMissed, Is.True);
            Assert.That(GetText(puzzle), Is.EqualTo("LASTMILE"));
            Assert.That(puzzle.Coins, Is.Zero);
            Assert.Throws<InvalidOperationException>(puzzle.AskForLetter);
        });
    }

    [Test]
    public void CreateRound_TakesNewWordsFirst([Range(1, 10)] int seed)
    {
        var newWords = WordCatalog.All.Take(3).Select(word => word.Text).ToList();
        var solved = WordCatalog.All.Skip(3).Select(word => word.Text).ToList();

        var texts = WordCatalog.CreateRound(new Random(seed), solved).Puzzles.Select(puzzle => puzzle.Word.Text).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(texts, Has.Count.EqualTo(WordCatalog.RoundSize));
            Assert.That(texts, Is.Unique);
            Assert.That(newWords, Is.SubsetOf(texts));
        });
    }

    [Test]
    public void AddWord_GivesCoinsOnlyTheFirstTime()
    {
        var progress = new PlayerProgress([], []);
        var word = WordCatalog.All[0];

        Assert.Multiple(() =>
        {
            Assert.That(progress.AddWord(Solve(new WordPuzzle(word, new Random(1)))), Is.EqualTo(3));
            Assert.That(progress.AddWord(Solve(new WordPuzzle(word, new Random(2)))), Is.Zero);
        });
    }

    [TestCase(true)]
    [TestCase(false)]
    public void AddWordRound_GivesWordMasterOnlyForAllWords(bool isPerfect)
    {
        var progress = new PlayerProgress([], []);
        var round = WordCatalog.CreateRound(new Random(1), []);

        while (!round.IsFinished)
        {
            if (isPerfect || round.Number > 1)
            {
                Solve(round.Current);
            }
            else
            {
                round.Current.AskForLetter();
                round.Current.AskForLetter();
                round.Current.AskForLetter();
            }

            round.MoveNext();
        }

        progress.AddWordRound(round);

        Assert.That(progress.Has(BadgeCatalog.WordMaster), Is.EqualTo(isPerfect));
    }

    // The board has tiles only for the letters A to Z, and the label must not give the word away
    [TestCaseSource(typeof(WordCatalog), nameof(WordCatalog.All))]
    public void Word_HasOnlyLettersAndIsNotInItsDefinition(SecretWord word)
    {
        Assert.Multiple(() =>
        {
            Assert.That(word.Text, Does.Match("^[A-Z]+( [A-Z]+)*$"));
            Assert.That(word.Definition, Does.Not.Contain(word.Text).IgnoreCase);
            Assert.That(WordCatalog.All.Count(other => other.Text == word.Text), Is.EqualTo(1));
        });
    }

    private static WordPuzzle Solve(WordPuzzle puzzle)
    {
        Fill(puzzle, puzzle.Word.Letters);
        puzzle.Check();

        return puzzle;
    }

    private static void Fill(WordPuzzle puzzle, string letters)
    {
        foreach (var letter in letters.Skip(puzzle.Misses))
        {
            puzzle.Place(puzzle.Tiles.First(tile => tile.Letter == letter && !puzzle.IsPlaced(tile)));
        }
    }

    private static string GetText(WordPuzzle puzzle)
    {
        return string.Concat(puzzle.Places.Select(tile => tile?.Letter ?? '_'));
    }
}
