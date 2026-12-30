using Microsoft.Data.Sqlite;
using ParcelJourney.Core;
using ParcelJourney.Core.Detective;

namespace ParcelJourney.Tests;

public class InvestigationTests
{
    private static readonly DetectiveCase Case = CaseCatalog.MissingParcel;

    private SqliteConnection _connection = null!;

    [SetUp]
    public void OpenDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        using var command = _connection.CreateCommand();
        command.CommandText = Case.SetupSql;
        command.ExecuteNonQuery();
    }

    [TearDown]
    public void CloseDatabase()
    {
        _connection.Dispose();
    }

    [Test]
    public void EveryStep_IsSolvedByItsSolutionButNotByItsStartQuery()
    {
        var investigation = new Investigation(Case);

        foreach (var step in Case.Steps)
        {
            Assert.That(investigation.Check(Run(step.StartQuery)).IsSolved, Is.False, step.StartQuery);
            Assert.That(investigation.Check(Run(step.Solution)).IsSolved, Is.True, step.Solution);

            if (!investigation.HasAllClues)
            {
                investigation.MoveNext();
            }
        }

        Assert.That(investigation.HasAllClues, Is.True);
    }

    [TestCase(0, "SELECT item FROM parcels WHERE status = 'Missing'", true)]
    [TestCase(0, "SELECT * FROM parcels WHERE id = 12", false)]
    [TestCase(0, "SELECT * FROM parcels WHERE id = 99", false)]
    [TestCase(1, "SELECT * FROM scans WHERE parcel_id = 42 ORDER BY scanned_at DESC LIMIT 1", true)]
    [TestCase(1, "SELECT * FROM scans WHERE place = 'Night warehouse'", false)]
    [TestCase(2, "SELECT visitor, note FROM visits WHERE arrived_at > '21:40' AND place = 'Night warehouse'", true)]
    [TestCase(2, "SELECT * FROM visits WHERE place = 'Night warehouse'", false)]
    [TestCase(2, "SELECT * FROM visits WHERE arrived_at > '21:40'", false)]
    public void Check_AcceptsOnlyResultsThatAnswerTheQuestion(int stepIndex, string sql, bool isSolved)
    {
        var investigation = new Investigation(Case);

        for (var index = 0; index < stepIndex; index++)
        {
            investigation.Check(Run(investigation.CurrentStep.Solution));
            investigation.MoveNext();
        }

        Assert.That(investigation.Check(Run(sql)).IsSolved, Is.EqualTo(isSolved));
    }

    [Test]
    public void Check_WithADatabaseError_ShowsTheError()
    {
        var feedback = new Investigation(Case).Check(new QueryResult([], [], "no such table: cats"));

        Assert.Multiple(() =>
        {
            Assert.That(feedback.IsSolved, Is.False);
            Assert.That(feedback.Message, Does.Contain("no such table: cats"));
        });
    }

    [Test]
    public void Tables_ShowTheRealColumns()
    {
        foreach (var table in Case.Tables)
        {
            Assert.That(Run($"SELECT * FROM {table.Name}").Columns, Is.EqualTo(table.Columns), table.Name);
        }
    }

    [Test]
    public void Accuse_ClosesTheCaseOnlyForTheOneGuiltySuspect()
    {
        var investigation = FindAllClues();

        foreach (var suspect in Case.Suspects.Where(suspect => !suspect.IsGuilty))
        {
            Assert.That(investigation.Accuse(suspect), Is.False, suspect.Name);
        }

        Assert.That(investigation.Accuse(Case.Suspects.Single(suspect => suspect.IsGuilty)), Is.True);
        Assert.That(new PlayerProgress([], []).AddCase(investigation), Is.EqualTo(new[] { BadgeCatalog.ParcelDetective }));
    }

    [Test]
    public void AccuseAndAddCase_BeforeTheEnd_Throw()
    {
        var investigation = new Investigation(Case);

        Assert.Multiple(() =>
        {
            Assert.Throws<InvalidOperationException>(() => investigation.MoveNext());
            Assert.Throws<InvalidOperationException>(() => investigation.Accuse(Case.Suspects[0]));
            Assert.Throws<InvalidOperationException>(() => new PlayerProgress([], []).AddCase(investigation));
        });
    }

    private Investigation FindAllClues()
    {
        var investigation = new Investigation(Case);
        investigation.Check(Run(investigation.CurrentStep.Solution));

        while (!investigation.HasAllClues)
        {
            investigation.MoveNext();
            investigation.Check(Run(investigation.CurrentStep.Solution));
        }

        return investigation;
    }

    private QueryResult Run(string sql)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();

        var columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToArray();
        var rows = new List<string[]>();

        while (reader.Read())
        {
            rows.Add(Enumerable.Range(0, reader.FieldCount).Select(index => reader.GetValue(index).ToString()!).ToArray());
        }

        return new QueryResult(columns, rows.ToArray(), null);
    }
}
