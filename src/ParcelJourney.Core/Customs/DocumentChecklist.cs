namespace ParcelJourney.Core.Customs;

public class DocumentChecklist
{
    private readonly IReadOnlyList<DocumentScenario> _scenarios;
    private readonly HashSet<ShippingDocument> _ticked = [];
    private int _index;

    public DocumentChecklist(IReadOnlyList<DocumentScenario> scenarios)
    {
        ArgumentOutOfRangeException.ThrowIfZero(scenarios.Count);

        _scenarios = scenarios;
    }

    public DocumentScenario CurrentScenario
    {
        get { return _scenarios[_index]; }
    }

    public int Number
    {
        get { return _index + 1; }
    }

    public int Total
    {
        get { return _scenarios.Count; }
    }

    public int Score { get; private set; }

    public int MaxScore
    {
        get { return _scenarios.Sum(scenario => scenario.Answers.Count); }
    }

    public int ScenarioScore
    {
        get { return CurrentScenario.Answers.Count(IsCorrect); }
    }

    public bool HasTicks
    {
        get { return _ticked.Count > 0; }
    }

    public bool IsChecked { get; private set; }

    public bool IsFinished { get; private set; }

    public bool IsTicked(ShippingDocument document)
    {
        return _ticked.Contains(document);
    }

    // An optional document is right with or without a tick
    public bool IsCorrect(DocumentAnswer answer)
    {
        return answer.Need == DocumentNeed.Optional
            || IsTicked(answer.Document) == (answer.Need == DocumentNeed.Needed);
    }

    public void Toggle(ShippingDocument document)
    {
        if (IsChecked)
        {
            throw new InvalidOperationException("The answers are already checked.");
        }

        if (!_ticked.Remove(document))
        {
            _ticked.Add(document);
        }
    }

    public void Check()
    {
        if (IsChecked)
        {
            throw new InvalidOperationException("The answers are already checked.");
        }

        if (!HasTicks)
        {
            throw new InvalidOperationException("Tick at least one document first.");
        }

        IsChecked = true;
        Score += ScenarioScore;
    }

    public void MoveNext()
    {
        if (!IsChecked)
        {
            throw new InvalidOperationException("Check the answers first.");
        }

        if (Number == Total)
        {
            IsFinished = true;
            return;
        }

        _index++;
        _ticked.Clear();
        IsChecked = false;
    }
}
