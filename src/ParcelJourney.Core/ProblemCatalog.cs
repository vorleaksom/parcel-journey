namespace ParcelJourney.Core;

public static class ProblemCatalog
{
    public const int ProblemsPerJourney = 2;

    public static readonly Problem FlightDelay = new()
    {
        Step = JourneyStep.Flight,
        Title = "Storm over the airport",
        Description = "The plane cannot take off today. What should the cat do?",
        RealLife = "Planes wait when the weather is dangerous. One late flight can also make a parcel miss its next connection.",
        Choices =
        [
            new ProblemChoice
            {
                Text = "Wait for the storm to pass",
                Result = "The cat took a nap, and the plane left the next day.",
                DelayDays = 1
            },
            new ProblemChoice
            {
                Text = "Book a seat on another plane",
                Result = "The parcel left on time from another airport.",
                ExtraCost = 12
            }
        ]
    };

    public static readonly Problem CustomsCheck = new()
    {
        Step = JourneyStep.Customs,
        Title = "Customs check",
        Description = "The customs officer wants to know what is inside. What should the cat do?",
        RealLife = "Customs uses the invoice to check what is inside and how much it is worth. Wrong or missing information is a common reason for delays, and calling a purchase a gift is a false declaration.",
        Choices =
        [
            new ProblemChoice
            {
                Text = "Send the invoice",
                Result = "The officer read the invoice and released the parcel.",
                DelayDays = 1
            },
            new ProblemChoice
            {
                Text = "Ask a customs expert for help",
                Result = "The expert answered every question the same day.",
                ExtraCost = 12
            },
            new ProblemChoice
            {
                Text = "Say it is only a gift",
                Result = "The officer opened the parcel, found the price tag and sent a fine.",
                DelayDays = 3,
                ExtraCost = 10,
                TrustLost = 10
            }
        ]
    };

    public static readonly Problem WrongAddress = new()
    {
        Step = JourneyStep.Delivery,
        Title = "House number is missing",
        Description = "The cat found the street, but not the house. What should it do?",
        RealLife = "An incomplete address is a common reason for a failed delivery. Check the house number and add a phone number, so the courier can reach you.",
        Choices =
        [
            new ProblemChoice
            {
                Text = "Call the customer",
                Result = "The customer gave the house number for the next delivery.",
                DelayDays = 1
            },
            new ProblemChoice
            {
                Text = "Use a parcel locker nearby",
                Result = "The parcel is safe in a locker, a short walk from home.",
                ExtraCost = 5,
                TrustLost = 8
            },
            new ProblemChoice
            {
                Text = "Guess the house",
                Result = "The neighbour's dog got the parcel. It took two days to get it back.",
                DelayDays = 2,
                TrustLost = 20
            }
        ]
    };

    public static readonly IReadOnlyList<Problem> All = [FlightDelay, CustomsCheck, WrongAddress];

    public static IReadOnlyList<Problem> PickRandom(Random random)
    {
        var problems = All.ToArray();
        random.Shuffle(problems);

        return problems.Take(ProblemsPerJourney).ToList();
    }
}
