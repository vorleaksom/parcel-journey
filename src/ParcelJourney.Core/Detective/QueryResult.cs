namespace ParcelJourney.Core.Detective;

public record QueryResult(string[] Columns, string[][] Rows, string? Error);
