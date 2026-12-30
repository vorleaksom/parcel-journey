namespace ParcelJourney.Core.Customs;

public class Quiz
{
    private readonly IReadOnlyList<QuizQuestion> _questions;
    private int _index;

    public Quiz(IReadOnlyList<QuizQuestion> questions)
    {
        ArgumentOutOfRangeException.ThrowIfZero(questions.Count);

        _questions = questions;
    }

    public QuizQuestion CurrentQuestion
    {
        get { return _questions[_index]; }
    }

    public int Number
    {
        get { return _index + 1; }
    }

    public int Total
    {
        get { return _questions.Count; }
    }

    public int Score { get; private set; }

    public string? GivenAnswer { get; private set; }

    public bool IsFinished { get; private set; }

    public bool IsCorrect
    {
        get { return GivenAnswer == CurrentQuestion.CorrectAnswer; }
    }

    public void Answer(string answer)
    {
        if (GivenAnswer != null)
        {
            throw new InvalidOperationException("This question already has an answer.");
        }

        if (!CurrentQuestion.Answers.Contains(answer))
        {
            throw new ArgumentException("This answer does not belong to the current question.", nameof(answer));
        }

        GivenAnswer = answer;

        if (IsCorrect)
        {
            Score++;
        }
    }

    public void MoveNext()
    {
        if (GivenAnswer == null)
        {
            throw new InvalidOperationException("Answer the question first.");
        }

        if (Number == Total)
        {
            IsFinished = true;
            return;
        }

        _index++;
        GivenAnswer = null;
    }
}
