namespace ParcelJourney.Core.Detective;

public static class CaseCatalog
{
    private static readonly CaseTable Parcels = new("parcels", ["id", "item", "destination", "status"]);

    private static readonly CaseTable Scans = new("scans", ["parcel_id", "place", "scanned_at"]);

    private static readonly CaseTable Visits = new("visits", ["visitor", "place", "arrived_at", "note"]);

    public static readonly DetectiveCase MissingParcel = new()
    {
        Title = "The missing parcel",
        Story = "Parcel 42 left Phnom Penh, but it never arrived in Tokyo. The customer is sad, and four cats look very innocent.",
        SetupSql = """
            CREATE TABLE parcels (id INTEGER, item TEXT, destination TEXT, status TEXT);
            INSERT INTO parcels VALUES
                (12, 'Wool cat toy', 'Osaka', 'Delivered'),
                (17, 'Paper cookbook', 'Tokyo', 'Delivered'),
                (23, 'Silk scarf', 'Kyoto', 'In transit'),
                (28, 'Coffee beans', 'Tokyo', 'In transit'),
                (35, 'Rubber duck', 'Nagoya', 'Delivered'),
                (42, 'Dried fish', 'Tokyo', 'Missing'),
                (47, 'Cotton cushion', 'Osaka', 'In transit'),
                (51, 'Tea cup', 'Tokyo', 'Delivered');

            CREATE TABLE scans (parcel_id INTEGER, place TEXT, scanned_at TEXT);
            INSERT INTO scans VALUES
                (28, 'Pick-up point', '08:45'),
                (42, 'Pick-up point', '09:10'),
                (47, 'Pick-up point', '09:25'),
                (23, 'Export hub', '13:50'),
                (42, 'Export hub', '14:30'),
                (28, 'Export hub', '15:05'),
                (47, 'Export hub', '15:20'),
                (23, 'Night warehouse', '20:55'),
                (28, 'Night warehouse', '21:15'),
                (42, 'Night warehouse', '21:40'),
                (47, 'Night warehouse', '21:50'),
                (23, 'Airport', '23:30'),
                (28, 'Airport', '23:35'),
                (47, 'Airport', '23:40');

            CREATE TABLE visits (visitor TEXT, place TEXT, arrived_at TEXT, note TEXT);
            INSERT INTO visits VALUES
                ('Pepper', 'Pick-up point', '09:00', 'Asked for a stamp'),
                ('Biscuit', 'Export hub', '13:40', 'Looked for a warm box'),
                ('Tofu', 'Export hub', '16:10', 'Cleaned the floor'),
                ('Biscuit', 'Night warehouse', '20:15', 'Smelled like fish'),
                ('Pepper', 'Night warehouse', '21:05', 'Left with an empty bag'),
                ('Tofu', 'Night warehouse', '22:05', 'Carried a mop'),
                ('Mango', 'Night warehouse', '22:20', 'Left with fish on the whiskers'),
                ('Pepper', 'Airport', '22:50', 'Left with a big bag'),
                ('Biscuit', 'Airport', '23:10', 'Slept on a suitcase');
            """,
        Tables = [Parcels, Scans, Visits],
        Steps =
        [
            new CaseStep
            {
                Question = "What is inside parcel 42?",
                Lesson = "SELECT * FROM parcels shows the whole table. WHERE keeps only the rows you want, for example WHERE id = 12.",
                Table = Parcels,
                StartQuery = "SELECT * FROM parcels",
                Hint = "Add this at the end: WHERE id = 42",
                Solution = "SELECT * FROM parcels WHERE id = 42",
                Clue = "Dried fish",
                MaxRows = 1,
                Found = "Dried fish! Now every cat in the building is a suspect. Even me."
            },
            new CaseStep
            {
                Question = "Where was parcel 42 scanned, and when was the last time?",
                Lesson = "Every scan is one row. In this table, the parcel number is in the parcel_id column.",
                Table = Scans,
                StartQuery = "SELECT * FROM scans",
                Hint = "Use WHERE again, but with parcel_id = 42",
                Solution = "SELECT * FROM scans WHERE parcel_id = 42",
                Clue = "21:40",
                MaxRows = 3,
                Found = "The last scan was at 21:40 in the Night warehouse. It never reached the airport, so something happened that night."
            },
            new CaseStep
            {
                Question = "Who came to the Night warehouse after 21:40?",
                Lesson = "AND joins two rules, and > means \"after\" for a time. Put text and times between single quotes, for example place = 'Airport'.",
                Table = Visits,
                StartQuery = "SELECT * FROM visits",
                Hint = "Use two rules: WHERE place = 'Night warehouse' AND arrived_at > '21:40'",
                Solution = "SELECT * FROM visits WHERE place = 'Night warehouse' AND arrived_at > '21:40'",
                Clue = "Mango",
                MaxRows = 2,
                Found = "Only two visitors came after the last scan. Read their notes, then name the thief."
            }
        ],
        Suspects =
        [
            new Suspect("Biscuit", false, "Biscuit did smell like fish, but came at 20:15. Parcel 42 was still there at 21:40."),
            new Suspect("Mango", true, "Mango says the box was open, so the fish needed a safe place. The safe place was a tummy."),
            new Suspect("Pepper", false, "Pepper had a big bag at the airport, but parcel 42 never got there."),
            new Suspect("Tofu", false, "Tofu was there, but only with a mop. Somebody has to clean up after us.")
        ],
        RealLife = "Delivery companies store every scan as a row in a database. When a parcel is missing, a few simple queries can show where it was last seen."
    };
}
