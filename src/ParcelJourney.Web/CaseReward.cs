using ParcelJourney.Core;

namespace ParcelJourney.Web;

// No coins when the player solved the case before
public record CaseReward(IReadOnlyList<Badge> NewBadges, int Coins);
