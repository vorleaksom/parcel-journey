namespace ParcelJourney.Core.Customs;

public static class QuizCatalog
{
    public static readonly IReadOnlyList<QuizQuestion> All =
    [
        new QuizQuestion
        {
            Text = "Which description helps customs the most?",
            Answers = ["Gift", "Wool cat toy", "Goods"],
            CorrectAnswer = "Wool cat toy",
            Explanation = "It says what the product is and what it is made of. \"Gift\" and \"goods\" could be anything."
        },
        new QuizQuestion
        {
            Text = "You bought headphones online. Can the seller write \"gift\" to avoid tax?",
            Answers = ["Yes, everybody does it", "Yes, if they are cheap", "No, it is a false declaration"],
            CorrectAnswer = "No, it is a false declaration",
            Explanation = "A purchase is not a gift. A false declaration can lead to a delay, a fine or a lost parcel."
        },
        new QuizQuestion
        {
            Text = "What does an HS code tell customs?",
            Answers = ["What the product is", "How heavy the parcel is", "Who the courier is"],
            CorrectAnswer = "What the product is",
            Explanation = "The HS code is a product number. Customs uses it to find the duty rate and the rules for the product."
        },
        new QuizQuestion
        {
            Text = "The goods are worth 100 and the duty is 5. Import tax is normally charged on...",
            Answers = ["5", "100", "105"],
            CorrectAnswer = "105",
            Explanation = "Import tax is normally charged on the customs value plus the duty."
        },
        new QuizQuestion
        {
            Text = "Customs asks what your parcel is worth. What should you send?",
            Answers = ["The invoice", "A photo of the box", "Nothing, just wait"],
            CorrectAnswer = "The invoice",
            Explanation = "The invoice shows what you bought and the price. A quick answer usually means a shorter delay."
        },
        new QuizQuestion
        {
            Text = "You buy shoes from another country, and the contract says DAP. Who pays the import tax?",
            Answers = ["The seller", "The buyer", "The courier"],
            CorrectAnswer = "The buyer",
            Explanation = "With DAP, the buyer clears the goods and pays the duty and tax. With DDP, the seller does it."
        }
    ];
}
