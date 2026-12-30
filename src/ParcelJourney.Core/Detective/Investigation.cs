namespace ParcelJourney.Core.Detective;

public class Investigation
{
    private int _stepIndex;

    public Investigation(DetectiveCase detectiveCase)
    {
        Case = detectiveCase;
    }

    public DetectiveCase Case { get; }

    public bool IsStepSolved { get; private set; }

    public bool IsClosed { get; private set; }

    public int StepNumber
    {
        get { return _stepIndex + 1; }
    }

    public CaseStep CurrentStep
    {
        get { return Case.Steps[_stepIndex]; }
    }

    public bool HasAllClues
    {
        get { return IsStepSolved && StepNumber == Case.Steps.Count; }
    }

    public StepFeedback Check(QueryResult result)
    {
        if (result.Error != null)
        {
            return new StepFeedback(false, $"The database did not understand that: {result.Error}");
        }

        if (result.Rows.Length == 0)
        {
            return new StepFeedback(false, "No rows. Check the spelling, the capital letters and the quotes.");
        }

        var hasClue = result.Rows.Any(row => row.Contains(CurrentStep.Clue));

        if (!hasClue)
        {
            return new StepFeedback(false, "Interesting, but the clue is not here. Read the question again.");
        }

        if (result.Rows.Length > CurrentStep.MaxRows)
        {
            return new StepFeedback(false, $"The clue is somewhere in these {result.Rows.Length} rows. Use WHERE to keep only the ones we need.");
        }

        IsStepSolved = true;

        return new StepFeedback(true, CurrentStep.Found);
    }

    public void MoveNext()
    {
        if (!IsStepSolved || HasAllClues)
        {
            throw new InvalidOperationException("There is no next question now.");
        }

        _stepIndex++;
        IsStepSolved = false;
    }

    public bool Accuse(Suspect suspect)
    {
        if (!HasAllClues)
        {
            throw new InvalidOperationException("Find all the clues first.");
        }

        IsClosed = suspect.IsGuilty;

        return IsClosed;
    }
}
