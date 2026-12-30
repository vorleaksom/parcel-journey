namespace ParcelJourney.Core.Customs;

public enum DescriptionLevel
{
    TooVague,
    AlmostThere,
    Good
}

public record DescriptionResult(DescriptionLevel Level, string Advice);
