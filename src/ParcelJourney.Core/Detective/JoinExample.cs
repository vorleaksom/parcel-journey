namespace ParcelJourney.Core.Detective;

public record JoinExample(JoinRow Left, JoinRow Right, string Value);

public record JoinRow(string Table, string Key, string Column, string ColumnValue);
