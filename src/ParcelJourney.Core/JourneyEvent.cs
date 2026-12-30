namespace ParcelJourney.Core;

public enum JourneyEventType
{
    Normal,
    Problem,
    Solution
}

public record JourneyEvent(int Day, JourneyEventType Type, string Text);
