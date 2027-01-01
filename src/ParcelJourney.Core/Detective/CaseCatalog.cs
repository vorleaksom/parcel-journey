namespace ParcelJourney.Core.Detective;

public static class CaseCatalog
{
    private static readonly CaseTable Parcels = new("parcels", ["id", "item", "destination", "status"]);

    private static readonly CaseTable Scans = new("scans", ["parcel_id", "place", "scanned_at"]);

    private static readonly CaseTable Visits = new("visits", ["visitor", "place", "arrived_at", "note"]);

    private static readonly CaseTable Orders = new("parcels", ["id", "item", "customer", "address"]);

    private static readonly CaseTable Deliveries = new("deliveries", ["parcel_id", "courier_id", "house", "note"]);

    private static readonly CaseTable Couriers = new("couriers", ["id", "name", "vehicle"]);

    public static readonly DetectiveCase MissingParcel = new()
    {
        Title = "The missing parcel",
        Coins = 15,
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
        SqlWords = ["SELECT", "*", "FROM", "WHERE", "AND", "=", ">"],
        Skills = ["SELECT", "WHERE", "AND"],
        Steps =
        [
            new CaseStep
            {
                Question = "What is inside parcel 42?",
                Lesson = "SELECT * FROM parcels shows the whole table. WHERE keeps only the rows you want, for example WHERE id = 12.",
                Tables = [Parcels],
                Names = Parcels.Columns,
                StartQuery = "SELECT * FROM parcels",
                Hint = "Add this at the end: WHERE id = 42",
                Solution = "SELECT * FROM parcels WHERE id = 42",
                Clues = ["Dried fish"],
                MaxRows = 1,
                Found = "Dried fish! Now every cat in the building is a suspect. Even me."
            },
            new CaseStep
            {
                Question = "Where was parcel 42 scanned, and when was the last time?",
                Lesson = "Every scan is one row. In this table, the parcel number is in the parcel_id column.",
                Tables = [Scans],
                Names = Scans.Columns,
                StartQuery = "SELECT * FROM scans",
                Hint = "Use WHERE again, but with parcel_id = 42",
                Solution = "SELECT * FROM scans WHERE parcel_id = 42",
                Clues = ["21:40"],
                MaxRows = 3,
                Found = "The last scan was at 21:40 in the Night warehouse. It never reached the airport, so something happened that night."
            },
            new CaseStep
            {
                Question = "Who came to the Night warehouse after 21:40?",
                Lesson = "AND joins two rules, and > means \"after\" for a time. Put text and times between single quotes, for example place = 'Airport'.",
                Tables = [Visits],
                Names = Visits.Columns,
                StartQuery = "SELECT * FROM visits",
                Hint = "Use two rules: WHERE place = 'Night warehouse' AND arrived_at > '21:40'",
                Solution = "SELECT * FROM visits WHERE place = 'Night warehouse' AND arrived_at > '21:40'",
                Clues = ["Mango"],
                MaxRows = 2,
                Found = "Only two visitors came after the last scan. Read their notes, then name the thief."
            }
        ],
        FinalQuestion = "Who took parcel 42?",
        Suspects =
        [
            new Suspect("Biscuit", false, "Biscuit did smell like fish, but came at 20:15. Parcel 42 was still there at 21:40."),
            new Suspect("Mango", true, "Mango says the box was open, so the fish needed a safe place. The safe place was a tummy."),
            new Suspect("Pepper", false, "Pepper had a big bag at the airport, but parcel 42 never got there."),
            new Suspect("Tofu", false, "Tofu was there, but only with a mop. Somebody has to clean up after us.")
        ],
        RealLife = "Delivery companies store every scan as a row in a database. When a parcel is missing, a few simple queries can show where it was last seen."
    };

    public static readonly DetectiveCase WrongHouse = new()
    {
        Title = "The wrong house",
        Coins = 25,
        Story = "Miso in Tokyo ordered warm slippers, but the box had a trumpet inside. Now nobody on the street can sleep, and four couriers say it was not them.",
        SetupSql = """
            CREATE TABLE parcels (id INTEGER, item TEXT, customer TEXT, address INTEGER);
            INSERT INTO parcels VALUES
                (52, 'Tea cup', 'Kiki', 3),
                (55, 'Rubber duck', 'Coco', 5),
                (58, 'Warm slippers', 'Miso', 7),
                (61, 'Trumpet', 'Bruno', 1),
                (64, 'Flower pot', 'Lola', 4),
                (67, 'Paper cookbook', 'Oscar', 2),
                (70, 'Cotton cushion', 'Kiki', 3),
                (73, 'Bicycle bell', 'Milo', 6);

            CREATE TABLE couriers (id INTEGER, name TEXT, vehicle TEXT);
            INSERT INTO couriers VALUES
                (1, 'Ginger', 'Bicycle'),
                (2, 'Luna', 'Scooter'),
                (3, 'Mochi', 'Van'),
                (4, 'Noodle', 'Skateboard');

            CREATE TABLE deliveries (parcel_id INTEGER, courier_id INTEGER, house INTEGER, note TEXT);
            INSERT INTO deliveries VALUES
                (52, 3, 3, 'Put it on the table'),
                (55, 2, 5, 'Two knocks, one big smile'),
                (58, 4, 1, 'Forgot my glasses today'),
                (61, 4, 7, 'Is this a 1 or a 7?'),
                (64, 1, 5, 'Lola asked me to leave it next door'),
                (67, 2, 2, 'Rang the bell'),
                (70, 3, 3, 'Customer is asleep on it'),
                (73, 1, 6, 'Tested the bell, it works');
            """,
        Tables = [Orders, Deliveries, Couriers],
        SqlWords = ["SELECT", "*", "FROM", "JOIN", "ON", "WHERE", "=", "<>"],
        Skills = ["JOIN", "ON", "<>"],
        Steps =
        [
            new CaseStep
            {
                Question = "Miso lives in house 7. What did the courier leave there?",
                Lesson = "The deliveries table only knows parcel numbers. The items are in the parcels table. JOIN puts the two tables together, and ON says which rows belong together.",
                Tables = [Orders, Deliveries],
                Names = ["house", "item", "customer", "address"],
                Example = new JoinExample(new JoinRow("deliveries", "parcel_id", "house", "3"), new JoinRow("parcels", "id", "item", "Tea cup"), "52"),
                StartQuery = """
                    SELECT house, item, customer
                    FROM deliveries
                    JOIN parcels ON deliveries.parcel_id = parcels.id
                    """,
                Hint = "The JOIN is ready. Add this at the end: WHERE house = 7",
                Solution = """
                    SELECT house, item, customer
                    FROM deliveries
                    JOIN parcels ON deliveries.parcel_id = parcels.id
                    WHERE house = 7
                    """,
                Clues = ["Trumpet"],
                MaxRows = 1,
                Found = "A trumpet, and it belongs to Bruno! So where are the slippers? Maybe this is not the only mistake."
            },
            new CaseStep
            {
                Question = "Which items were left at the wrong house?",
                Lesson = "After a JOIN, you can compare columns from both tables. The house column is where the courier left the parcel, and address is where it should be. <> means \"is not the same as\".",
                Tables = [Orders, Deliveries],
                Names = ["house", "item", "customer", "address"],
                StartQuery = """
                    SELECT item, house, address
                    FROM deliveries
                    JOIN parcels ON deliveries.parcel_id = parcels.id
                    """,
                Hint = "Compare the two columns at the end: WHERE house <> address",
                Solution = """
                    SELECT item, house, address
                    FROM deliveries
                    JOIN parcels ON deliveries.parcel_id = parcels.id
                    WHERE house <> address
                    """,
                Clues = ["Warm slippers", "Trumpet", "Flower pot"],
                MaxRows = 3,
                Found = "Three parcels! The slippers and the trumpet changed places, and a flower pot is next door. Now we need names."
            },
            new CaseStep
            {
                Question = "Which courier carried each of these three items?",
                Lesson = "This query asks for a name, but names are in the couriers table. You can add another JOIN under the first one. Couriers match when deliveries.courier_id = couriers.id.",
                Tables = [Orders, Deliveries, Couriers],
                Names = ["couriers", "deliveries.courier_id", "couriers.id", "name", "item", "note"],
                Example = new JoinExample(new JoinRow("deliveries", "courier_id", "house", "5"), new JoinRow("couriers", "id", "name", "Luna"), "2"),
                StartQuery = """
                    SELECT item, name, note
                    FROM deliveries
                    JOIN parcels ON deliveries.parcel_id = parcels.id
                    WHERE house <> address
                    """,
                Hint = "Put this line above WHERE: JOIN couriers ON deliveries.courier_id = couriers.id",
                Solution = """
                    SELECT item, name, note
                    FROM deliveries
                    JOIN parcels ON deliveries.parcel_id = parcels.id
                    JOIN couriers ON deliveries.courier_id = couriers.id
                    WHERE house <> address
                    """,
                Clues = ["Trumpet", "Noodle", "Ginger"],
                MaxRows = 3,
                Found = "Two couriers, but only one mixed up the houses. Read their notes, then name the cat."
            }
        ],
        FinalQuestion = "Who mixed up the houses?",
        Suspects =
        [
            new Suspect("Ginger", false, "Ginger did leave the flower pot next door, but Lola asked for that."),
            new Suspect("Luna", false, "Luna took the rubber duck and the cookbook to the right houses. Good job, Luna!"),
            new Suspect("Mochi", false, "Mochi went to house 3 twice, and both parcels were for Kiki. Nothing wrong here."),
            new Suspect("Noodle", true, "Noodle forgot the glasses, and 1 looked just like 7. Now Miso has warm feet, Bruno has the trumpet, and house 1 is the loud one.")
        ],
        RealLife = "Real systems keep parcels, deliveries and couriers in separate tables, so each fact is saved only once. JOIN brings them back together, for example to see who delivered what."
    };

    public static readonly IReadOnlyList<DetectiveCase> All = [MissingParcel, WrongHouse];
}
