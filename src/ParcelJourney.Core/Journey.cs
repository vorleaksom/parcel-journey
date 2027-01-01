namespace ParcelJourney.Core;

public class Journey
{
    public const string FromCity = "Phnom Penh";

    private const int ThreeStarHappiness = 73;
    private const int TwoStarHappiness = 40;

    private readonly IReadOnlyList<Problem> _problems;
    private readonly List<JourneyEvent> _history = [];
    private int _trustLost;

    public Journey(Parcel parcel, IReadOnlyList<Problem> problems)
    {
        Parcel = parcel;
        _problems = problems;

        AddEvent(JourneyEventType.Normal, GetStepText(CurrentStep));
    }

    public Parcel Parcel { get; }

    public string ToCity
    {
        get { return Parcel.Destination.City; }
    }

    public IReadOnlyList<Problem> Problems
    {
        get { return _problems; }
    }

    public JourneyStep CurrentStep { get; private set; } = JourneyStep.OrderPlaced;

    public JourneyStatus Status { get; private set; } = JourneyStatus.InTransit;

    public Problem? ActiveProblem { get; private set; }

    public int DaysSpent { get; private set; }

    public int DelayDays { get; private set; }

    public int ExtraCost { get; private set; }

    public IReadOnlyList<JourneyEvent> History
    {
        get { return _history; }
    }

    // From 0 to 100: delays, extra costs and bad ideas make the customer less happy
    public int Happiness
    {
        get
        {
            var delayPenalty = DelayDays * Parcel.Service.DelayPenalty;
            var happiness = 100 - delayPenalty - ExtraCost - _trustLost;

            return Math.Max(happiness, 0);
        }
    }

    public int Stars
    {
        get
        {
            if (Happiness >= ThreeStarHappiness)
            {
                return 3;
            }

            return Happiness >= TwoStarHappiness ? 2 : 1;
        }
    }

    public void MoveNext()
    {
        if (Status != JourneyStatus.InTransit)
        {
            throw new InvalidOperationException($"The parcel cannot move when its status is {Status}.");
        }

        if (CurrentStep == JourneyStep.Delivery)
        {
            Status = JourneyStatus.Delivered;
            AddEvent(JourneyEventType.Normal, $"Delivered! The customer has the {Parcel.Contents}.");
            return;
        }

        CurrentStep++;
        DaysSpent += Parcel.Service.DaysPerStep.GetValueOrDefault(CurrentStep);
        AddEvent(JourneyEventType.Normal, GetStepText(CurrentStep));

        ActiveProblem = _problems.FirstOrDefault(problem => problem.Step == CurrentStep);
        if (ActiveProblem != null)
        {
            Status = JourneyStatus.NeedsAction;
            AddEvent(JourneyEventType.Problem, ActiveProblem.Title);
        }
    }

    public void Solve(ProblemChoice choice)
    {
        if (ActiveProblem == null)
        {
            throw new InvalidOperationException("There is no problem to solve.");
        }

        if (!ActiveProblem.Choices.Contains(choice))
        {
            throw new ArgumentException("This choice does not belong to the current problem.", nameof(choice));
        }

        DaysSpent += choice.DelayDays;
        DelayDays += choice.DelayDays;
        ExtraCost += choice.ExtraCost;
        _trustLost += choice.TrustLost;

        ActiveProblem = null;
        Status = JourneyStatus.InTransit;
        AddEvent(JourneyEventType.Solution, choice.Result);
    }

    private void AddEvent(JourneyEventType type, string text)
    {
        _history.Add(new JourneyEvent(DaysSpent, type, text));
    }

    private string GetStepText(JourneyStep step)
    {
        return step switch
        {
            JourneyStep.OrderPlaced => $"Order placed. Num Num is packing the {Parcel.Contents}.",
            JourneyStep.PickedUp => $"Num Num picked up the parcel in {FromCity}.",
            JourneyStep.ExportHub => "The parcel is sorted at the export hub, and Cambodian customs gets its details.",
            JourneyStep.Flight => $"The parcel is ready to fly to {ToCity}.",
            JourneyStep.Customs => $"The parcel arrived at customs in {ToCity}.",
            JourneyStep.Delivery => "Num Num is out for delivery.",
            _ => throw new ArgumentOutOfRangeException(nameof(step), step, null)
        };
    }
}
