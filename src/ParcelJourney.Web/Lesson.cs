using ParcelJourney.Core;

namespace ParcelJourney.Web;

public record Lesson(Problem Problem, ProblemChoice Choice, int HappinessLost);
