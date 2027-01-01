using ParcelJourney.Core;
using ParcelJourney.Core.Destinations;

namespace ParcelJourney.Web;

// The coins are for the stars and the two games, without the badges
public record JourneyReward(IReadOnlyList<Badge> NewBadges, int Coins, Destination? OpenedCity = null);
