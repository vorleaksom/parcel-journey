using ParcelJourney.Core.Customs;
using ParcelJourney.Core.Detective;

namespace ParcelJourney.Core;

public class PlayerProgress
{
    private readonly HashSet<string> _badgeNames;
    private readonly HashSet<string> _problemTitles;

    public PlayerProgress(IEnumerable<string> badgeNames, IEnumerable<string> problemTitles)
    {
        // Old or damaged saved data can hold names that no longer exist
        _badgeNames = badgeNames.Intersect(BadgeCatalog.All.Select(badge => badge.Name)).ToHashSet();
        _problemTitles = problemTitles.Intersect(ProblemCatalog.All.Select(problem => problem.Title)).ToHashSet();
    }

    public IReadOnlyCollection<string> BadgeNames
    {
        get { return _badgeNames; }
    }

    public IReadOnlyCollection<string> ProblemTitles
    {
        get { return _problemTitles; }
    }

    public bool Has(Badge badge)
    {
        return _badgeNames.Contains(badge.Name);
    }

    // Returns only the badges that are new for the player
    public IReadOnlyList<Badge> AddJourney(Journey journey)
    {
        if (journey.Status != JourneyStatus.Delivered)
        {
            throw new InvalidOperationException("The parcel is not delivered yet.");
        }

        _problemTitles.UnionWith(journey.Problems.Select(problem => problem.Title));

        var isOnTime = journey.DelayDays == 0;
        var earned = new List<Badge>();

        if (isOnTime)
        {
            earned.Add(BadgeCatalog.PerfectDelivery);
        }

        if (isOnTime && journey.Parcel.Service == DeliveryService.Express)
        {
            earned.Add(BadgeCatalog.SpeedyCourier);
        }

        if (journey.Stars == 3)
        {
            earned.Add(BadgeCatalog.HappyCustomer);
        }

        if (_problemTitles.Count == ProblemCatalog.All.Count)
        {
            earned.Add(BadgeCatalog.JourneyMaster);
        }

        return AddNew(earned);
    }

    public IReadOnlyList<Badge> AddChecklist(DocumentChecklist checklist)
    {
        if (!checklist.IsFinished)
        {
            throw new InvalidOperationException("The checklist is not finished yet.");
        }

        return checklist.Score == checklist.MaxScore ? AddNew([BadgeCatalog.CustomsExpert]) : [];
    }

    public IReadOnlyList<Badge> AddCase(Investigation investigation)
    {
        if (!investigation.IsClosed)
        {
            throw new InvalidOperationException("The case is not closed yet.");
        }

        return AddNew([BadgeCatalog.ParcelDetective]);
    }

    private List<Badge> AddNew(IEnumerable<Badge> earned)
    {
        return earned.Where(badge => _badgeNames.Add(badge.Name)).ToList();
    }
}
