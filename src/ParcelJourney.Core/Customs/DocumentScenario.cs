namespace ParcelJourney.Core.Customs;

public enum DocumentNeed
{
    Needed,
    Optional,
    NotNeeded
}

public record DocumentAnswer(ShippingDocument Document, DocumentNeed Need, string Reason);

public record DocumentScenario(string Title, string Story, IReadOnlyList<DocumentAnswer> Answers);
