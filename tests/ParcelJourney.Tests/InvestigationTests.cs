using Microsoft.Data.Sqlite;
using ParcelJourney.Core;
using ParcelJourney.Core.Detective;

namespace ParcelJourney.Tests;

public class InvestigationTests
{
    private SqliteConnection _connection = null!;

    private static IEnumerable<TestCaseData> Cases
    {
        get { return CaseCatalog.All.Select(detectiveCase => new TestCaseData(detectiveCase).SetArgDisplayNames(detectiveCase.Title)); }
    }

    [SetUp]
    public void OpenDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
    }

    [TearDown]
    public void CloseDatabase()
    {
        _connection.Dispose();
    }

    [TestCaseSource(nameof(Cases))]
    public void EveryStep_IsSolvedByItsSolutionButNotByItsStartQuery(DetectiveCase detectiveCase)
    {
        var investigation = Open(detectiveCase);

        foreach (var step in detectiveCase.Steps)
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
    public void MissingParcel_AcceptsOnlyResultsThatAnswerTheQuestion(int stepIndex, string sql, bool isSolved)
    {
        var investigation = OpenAtStep(CaseCatalog.MissingParcel, stepIndex);

        Assert.That(investigation.Check(Run(sql)).IsSolved, Is.EqualTo(isSolved));
    }

    [TestCase(0, "SELECT p.item FROM parcels p JOIN deliveries d ON d.parcel_id = p.id WHERE d.house = 7", true)]
    [TestCase(0, "SELECT item FROM parcels WHERE customer = 'Miso'", false)]
    [TestCase(1, "SELECT * FROM parcels JOIN deliveries ON parcel_id = id WHERE address != house", true)]
    [TestCase(1, "SELECT * FROM parcels JOIN deliveries ON parcel_id = id WHERE house = 7", false)]
    [TestCase(1, "SELECT * FROM deliveries, parcels WHERE house <> address", false)]
    [TestCase(2, "SELECT item, name FROM parcels p JOIN deliveries d ON d.parcel_id = p.id JOIN couriers c ON c.id = d.courier_id WHERE house <> address", true)]
    [TestCase(2, "SELECT * FROM couriers", false)]
    [TestCase(2, "SELECT item, name FROM deliveries JOIN parcels ON parcel_id = parcels.id JOIN couriers WHERE house <> address", false)]
    public void WrongHouse_AcceptsOnlyResultsThatAnswerTheQuestion(int stepIndex, string sql, bool isSolved)
    {
        var investigation = OpenAtStep(CaseCatalog.WrongHouse, stepIndex);

        Assert.That(investigation.Check(Run(sql)).IsSolved, Is.EqualTo(isSolved));
    }

    [Test]
    public void Check_WithADatabaseError_ShowsTheError()
    {
        var feedback = Open(CaseCatalog.MissingParcel).Check(Run("SELECT * FROM cats"));

        Assert.Multiple(() =>
        {
            Assert.That(feedback.IsSolved, Is.False);
            Assert.That(feedback.Message, Does.Contain("no such table: cats"));
        });
    }

    [TestCaseSource(nameof(Cases))]
    public void Tables_ShowTheRealColumns(DetectiveCase detectiveCase)
    {
        Open(detectiveCase);

        foreach (var table in detectiveCase.Tables)
        {
            Assert.That(Run($"SELECT * FROM {table.Name}").Columns, Is.EqualTo(table.Columns), table.Name);
        }
    }

    [TestCaseSource(nameof(Cases))]
    public void Accuse_ClosesTheCaseOnlyForTheOneGuiltySuspect(DetectiveCase detectiveCase)
    {
        var investigation = OpenAtStep(detectiveCase, detectiveCase.Steps.Count - 1);
        investigation.Check(Run(investigation.CurrentStep.Solution));

        foreach (var suspect in detectiveCase.Suspects.Where(suspect => !suspect.IsGuilty))
        {
            Assert.That(investigation.Accuse(suspect), Is.False, suspect.Name);
        }

        Assert.That(investigation.Accuse(detectiveCase.Suspects.Single(suspect => suspect.IsGuilty)), Is.True);

        var progress = new PlayerProgress([], []);
        Assert.That(progress.AddCase(investigation), Is.EqualTo(new[] { BadgeCatalog.ParcelDetective }));
        Assert.That(progress.HasSolved(detectiveCase), Is.True);
    }

    [Test]
    public void AccuseAndAddCase_BeforeTheEnd_Throw()
    {
        var investigation = Open(CaseCatalog.MissingParcel);

        Assert.Multiple(() =>
        {
            Assert.Throws<InvalidOperationException>(() => investigation.MoveNext());
            Assert.Throws<InvalidOperationException>(() => investigation.Accuse(investigation.Case.Suspects[0]));
            Assert.Throws<InvalidOperationException>(() => new PlayerProgress([], []).AddCase(investigation));
        });
    }

    private Investigation Open(DetectiveCase detectiveCase)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = detectiveCase.SetupSql;
        command.ExecuteNonQuery();

        return new Investigation(detectiveCase);
    }

    private Investigation OpenAtStep(DetectiveCase detectiveCase, int stepIndex)
    {
        var investigation = Open(detectiveCase);

        for (var index = 0; index < stepIndex; index++)
        {
            investigation.Check(Run(investigation.CurrentStep.Solution));
            investigation.MoveNext();
        }

        return investigation;
    }

    private QueryResult Run(string sql)
    {
        try
        {
            return Read(sql);
        }
        catch (SqliteException error)
        {
            return new QueryResult([], [], error.Message);
        }
    }

    private QueryResult Read(string sql)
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
