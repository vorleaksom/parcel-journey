namespace ParcelJourney.Core;

public static class ProblemCatalog
{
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
        CausedBy = PackingMistake.VagueDescription,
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
        CausedBy = PackingMistake.ShortAddress,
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

    public static readonly Problem DamagedBox = new()
    {
        Step = JourneyStep.ExportHub,
        CausedBy = PackingMistake.ThinBox,
        Title = "The box is damaged",
        Description = "A corner of the box is open at the export hub. What should the cat do?",
        RealLife = "Parcels are moved and sorted many times on the way. A strong box with padding inside protects the product best.",
        Choices =
        [
            new ProblemChoice
            {
                Text = "Pack it again in a new box",
                Result = "The cat used a stronger box and a lot of padding.",
                ExtraCost = 8
            },
            new ProblemChoice
            {
                Text = "Check the product and repair the box",
                Result = "The product was fine, and the box was repaired by the next morning.",
                DelayDays = 1
            },
            new ProblemChoice
            {
                Text = "Send it as it is",
                Result = "The box opened again on the way. The product is safe, but it has paw prints on it.",
                TrustLost = 25
            }
        ]
    };

    public static readonly Problem BatteryInside = new()
    {
        Step = JourneyStep.Flight,
        OnlyFor = "headphones",
        Title = "There is a battery inside",
        Description = "The airline wants to know more about the battery in the headphones. What should the cat do?",
        RealLife = "Many wireless headphones and phones have a lithium battery. It can catch fire, so airlines and couriers have special rules. Check them before you send one.",
        Choices =
        [
            new ProblemChoice
            {
                Text = "Send the battery details",
                Result = "The airline checked the details and accepted the parcel the next day.",
                DelayDays = 1
            },
            new ProblemChoice
            {
                Text = "Use a courier for battery parcels",
                Result = "A special courier took the parcel the same day.",
                ExtraCost = 13
            },
            new ProblemChoice
            {
                Text = "Say there is no battery",
                Result = "The scanner found the battery, and the parcel missed two flights.",
                DelayDays = 2,
                TrustLost = 15
            }
        ]
    };

    public static readonly Problem PriceMismatch = new()
    {
        Step = JourneyStep.Customs,
        Title = "The price does not match",
        Description = "The declaration says $50, but the invoice says $150. What should the cat do?",
        RealLife = "Duty and tax are calculated from the value, so customs can compare the declaration with the invoice. Both must show the price that was really paid.",
        Choices =
        [
            new ProblemChoice
            {
                Text = "Correct the declaration",
                Result = "Customs accepted the correct price the next day.",
                DelayDays = 1
            },
            new ProblemChoice
            {
                Text = "Ask a customs expert to correct it",
                Result = "The expert corrected the declaration the same day.",
                ExtraCost = 12
            },
            new ProblemChoice
            {
                Text = "Change the invoice to $50",
                Result = "The officer noticed the new number. A false invoice is illegal, and there was a fine.",
                DelayDays = 3,
                ExtraCost = 15,
                TrustLost = 10
            }
        ]
    };

    public static readonly Problem SurpriseTax = new()
    {
        Step = JourneyStep.Customs,
        Title = "A surprise tax bill",
        Description = "The customer did not know about the import tax, and the parcel has to wait. What should the cat do?",
        RealLife = "The price in an online shop does not always include duty and import tax. Some countries do not charge them on low-value parcels, but these limits are changing. Check the limit and who pays before you order.",
        Choices =
        [
            new ProblemChoice
            {
                Text = "Explain the bill and wait",
                Result = "The customer understood the bill and paid it the next day.",
                DelayDays = 1
            },
            new ProblemChoice
            {
                Text = "Pay it for the customer",
                Result = "The cat paid the tax, and the parcel was released the same day.",
                ExtraCost = 14
            },
            new ProblemChoice
            {
                Text = "Sit on the bill",
                Result = "The cat sat on the bill for two days. The tax did not go away.",
                DelayDays = 2,
                TrustLost = 10
            }
        ]
    };

    public static readonly Problem NobodyHome = new()
    {
        Step = JourneyStep.Delivery,
        Title = "Nobody is home",
        Description = "The cat rang the bell three times. What should it do?",
        RealLife = "After a missed delivery, the courier usually tries again or takes the parcel to a pick-up point. Some couriers let you choose the day or the place.",
        Choices =
        [
            new ProblemChoice
            {
                Text = "Come back tomorrow",
                Result = "The customer opened the door the next day.",
                DelayDays = 1
            },
            new ProblemChoice
            {
                Text = "Take it to a pick-up point",
                Result = "The parcel is waiting at the shop around the corner.",
                ExtraCost = 5,
                TrustLost = 6
            },
            new ProblemChoice
            {
                Text = "Leave it at the door",
                Result = "It rained all afternoon, and now the box looks like soup.",
                TrustLost = 30
            }
        ]
    };

    public static readonly IReadOnlyList<Problem> All =
    [
        FlightDelay,
        CustomsCheck,
        WrongAddress,
        DamagedBox,
        BatteryInside,
        PriceMismatch,
        SurpriseTax,
        NobodyHome
    ];

    // Every packing mistake brings its own problem, and there is always one surprise at another step.
    // A surprise that the player has not met yet comes first.
    public static IReadOnlyList<Problem> PickRandom(Random random, Parcel parcel, IReadOnlyCollection<string> metTitles)
    {
        var fromPacking = All
            .Where(problem => problem.CausedBy != null && parcel.Mistakes.Contains(problem.CausedBy.Value))
            .ToList();
        var surprises = All
            .Where(problem => problem.CausedBy == null)
            .Where(problem => problem.OnlyFor == null || problem.OnlyFor == parcel.Contents)
            .Where(problem => fromPacking.All(other => other.Step != problem.Step))
            .ToList();
        var newSurprises = surprises.Where(problem => !metTitles.Contains(problem.Title)).ToList();
        var candidates = newSurprises.Count > 0 ? newSurprises : surprises;
        var surprise = candidates[random.Next(candidates.Count)];

        return [.. fromPacking, surprise];
    }
}
