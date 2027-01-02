namespace ParcelJourney.Core.Detective;

public static class CaseCatalog
{
    public static readonly DetectiveCase ColdPaws = new()
    {
        Title = "The cold paws",
        Customer = "Miso",
        Story = "The app says \"Delivered\", but my paws say \"cold\"! Where are my slippers?",
        Item = "Warm slippers",
        City = "Tokyo",
        Address = "House 7, blue door",
        Weight = "0.6 kg",
        LastWeight = "0.6 kg",
        Scans =
        [
            new CaseScan(1, "09:10", "Phnom Penh", "Picked up"),
            new CaseScan(1, "17:30", "Export hub", "Ready to fly"),
            new CaseScan(4, "08:20", "Tokyo customs", "Cleared"),
            new CaseScan(5, "10:45", "Front door", "Delivered")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"I was home all day, and nobody rang. I even looked under the cat. That was me.\"",
            [ParcelCheck.Courier] = "\"I put it at the door! I forgot my glasses that day, but the number looked right.\"",
            [ParcelCheck.Photo] = "The photo shows the parcel at a red door with a big 1.",
            [ParcelCheck.Shelves] = "Nothing here. The parcel left the depot on day 5.",
            [ParcelCheck.Weight] = "0.6 kg at the start and 0.6 kg at the end. Nobody opened this box.",
            [ParcelCheck.Customs] = "\"We cleared it on day 4. Very fluffy. No problem at all.\""
        },
        Photo = new DoorPhoto("red", "1", HasParcel: true),
        Fate = ParcelFate.OtherHouse,
        Found = "The courier read 1 and not 7. The slippers are at house 1, and somebody there has very warm feet.",
        Helps =
        [
            new HelpChoice("Send the courier back to house 1", true, "The courier got the slippers back, with glasses on this time. Miso has not taken them off since."),
            new HelpChoice("Tell Miso that the app says \"Delivered\"", false, "Miso knows. Miso has read it forty times, with cold paws. The courier should go back to house 1."),
            new HelpChoice("Send new slippers and forget the old ones", false, "It works, but it takes another week and costs double. The first pair was only six houses away!")
        ],
        RealLife = "\"Delivered\" does not always mean at the right door. The delivery photo and the courier are a good start, and the neighbours often know more."
    };

    public static readonly DetectiveCase NoName = new()
    {
        Title = "The box with no name",
        Customer = "Kiki",
        Story = "My tea cup has not moved for a week. I am drinking tea from a bowl, like an animal!",
        Item = "Tea cup",
        City = "Sydney",
        Address = "House 3, green door",
        Weight = "0.4 kg",
        LastWeight = "0.4 kg",
        Scans =
        [
            new CaseScan(1, "08:50", "Phnom Penh", "Picked up"),
            new CaseScan(1, "16:05", "Export hub", "Arrived"),
            new CaseScan(1, "18:40", "Export hub", "On the sorting belt")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"The sender used a cute little sticker for the address. It did not stick very well.\"",
            [ParcelCheck.Courier] = "\"I took every parcel to the export hub. I counted them twice, and then I had a snack.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "One box here has no address at all. Something inside goes \"clink\".",
            [ParcelCheck.Weight] = "The belt weighed it: 0.4 kg, the same as at the start. The cup is still inside.",
            [ParcelCheck.Customs] = "\"We have never seen it. It did not leave the country.\""
        },
        Shelf = ShelfState.NoLabel,
        Fate = ParcelFate.NoLabel,
        Found = "The label fell off on the sorting belt. Without it, nobody knew where the box should go, so it waited on a shelf.",
        Helps =
        [
            new HelpChoice("Check what is inside and print a new label", true, "One tea cup, as expected! With a new label, it flew out the same night. Kiki says goodbye to the bowl."),
            new HelpChoice("Put the box back and wait for a sign", false, "The box waited. You waited. Kiki waited. It only needed a new label."),
            new HelpChoice("Ask Kiki to come and get it", false, "Kiki lives in Sydney, and the box is in Phnom Penh. That is a long walk for tea. A new label was enough.")
        ],
        RealLife = "Labels do fall off. Some post offices can open such a parcel to look for an address. Tip: put a paper with both addresses inside the box too."
    };

    public static readonly DetectiveCase LonelyDuck = new()
    {
        Title = "The lonely duck",
        Customer = "Coco",
        Story = "My rubber duck should be here today. The bath is ready. The duck is not!",
        Item = "Rubber duck",
        City = "Paris",
        Address = "House 5, yellow door",
        Weight = "0.3 kg",
        LastWeight = "0.3 kg",
        Scans =
        [
            new CaseScan(1, "10:15", "Phnom Penh", "Picked up"),
            new CaseScan(2, "01:30", "Export hub", "Ready to fly"),
            new CaseScan(4, "11:20", "Paris customs", "Cleared"),
            new CaseScan(5, "07:05", "Paris depot", "Put on a truck")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"Nobody came today, and there is no card at my door. The bath is getting cold.\"",
            [ParcelCheck.Courier] = "\"Coco's street is on my route, truck 4. But I had no duck today. Truck 5 was strangely full.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "The shelf is empty. The list says that the parcel went out with truck 5.",
            [ParcelCheck.Weight] = "0.3 kg at every scan. The duck is not on a diet.",
            [ParcelCheck.Customs] = "\"We cleared it on day 4. We also pressed it. It squeaks.\""
        },
        Fate = ParcelFate.WrongWay,
        Found = "The duck went on truck 5, but Coco's street is on the route of truck 4. Now it is seeing another part of Paris.",
        Helps =
        [
            new HelpChoice("Call truck 5 and tell Coco the new day", true, "Truck 5 brought the duck back in the evening, and truck 4 delivered it the next day. Coco filled the bath again."),
            new HelpChoice("Say nothing and hope that it comes back", false, "It came back, but Coco was worried for days. One phone call to truck 5 was faster."),
            new HelpChoice("Give the money back today", false, "Too early! The duck arrived two days later. Now Coco has the money and the duck, and smiles a lot.")
        ],
        RealLife = "This is called a misrouted parcel. The next scan often shows the mistake, and the parcel goes back to the right route, usually one or more days later."
    };

    public static readonly DetectiveCase SilentTrumpet = new()
    {
        Title = "The silent trumpet",
        Customer = "Bruno",
        Story = "My trumpet landed in Japan five days ago, and then silence. My neighbours are happy. I am not!",
        Item = "Trumpet",
        City = "Tokyo",
        Address = "House 1, red door",
        Weight = "1.5 kg",
        LastWeight = "1.5 kg",
        Scans =
        [
            new CaseScan(1, "11:25", "Phnom Penh", "Picked up"),
            new CaseScan(1, "19:00", "Export hub", "Ready to fly"),
            new CaseScan(3, "06:40", "Tokyo airport", "Landed")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"I did get a letter with a lot of stamps. I thought it was an advert, so I sat on it.\"",
            [ParcelCheck.Courier] = "\"I don't have it. The airport did not give it to us yet.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "It never came to our depot. Its place on the shelf is still free.",
            [ParcelCheck.Weight] = "1.5 kg at the start and 1.5 kg at the airport. Nothing is missing.",
            [ParcelCheck.Customs] = "\"It is here! The form says \"music thing\" and shows no price. We wrote to Bruno, but nobody answered.\""
        },
        Fate = ParcelFate.AtCustoms,
        Found = "Customs is waiting for an answer. The form was too vague, and the letter is under Bruno.",
        Helps =
        [
            new HelpChoice("Ask Bruno for the invoice and send it to customs", true, "The invoice says \"brass trumpet\" and shows the price. Customs cleared it, and the neighbours bought earplugs."),
            new HelpChoice("Ask customs to hurry up", false, "Officer Cat has a comfortable chair and a lot of time. Only the invoice gets the trumpet out."),
            new HelpChoice("Send a second trumpet with the same form", false, "Now customs has two music things. They need the invoice, not a band.")
        ],
        RealLife = "Customs can hold a parcel when a paper is missing or the description is vague. Often the receiver gets a message. A fast answer is the best way to get the parcel moving."
    };

    public static readonly DetectiveCase LightBox = new()
    {
        Title = "The light box",
        Customer = "Lola",
        Story = "I sent dried fish to my grandma. She has waited a week, and a hungry grandma is a dangerous grandma!",
        Item = "Dried fish",
        City = "Tokyo",
        Address = "House 4, yellow door",
        Weight = "1.0 kg",
        LastWeight = "0.1 kg",
        Scans =
        [
            new CaseScan(1, "09:40", "Phnom Penh", "Picked up"),
            new CaseScan(1, "15:10", "Export hub", "Arrived"),
            new CaseScan(1, "21:40", "Night warehouse", "On the shelf")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"It was the best fish of the market. You could smell it from the street. Everybody could.\"",
            [ParcelCheck.Courier] = "\"Mango had the night shift, and did not want any dinner. Mango always wants dinner.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "An open box, a few crumbs, and two eyes in the dark.",
            [ParcelCheck.Weight] = "1.0 kg at the start, but only 0.1 kg now. That is the weight of an empty box.",
            [ParcelCheck.Customs] = "\"No fish came to us. Sadly.\""
        },
        Shelf = ShelfState.OpenBox,
        Fate = ParcelFate.TakenByCat,
        Thief = new CatThief("Mango", "gets no fish for one week."),
        Found = "Mango says that the fish needed a safe place. The safe place was a tummy.",
        Helps =
        [
            new HelpChoice("Say sorry and send new fish in a strong box", true, "Grandma got her fish, and the box was too strong for paws. She sent a thank-you card. It smells like fish."),
            new HelpChoice("Send the box as it is", false, "Grandma opened a box of air. Then she called you. Then she called your boss. New fish was the right idea."),
            new HelpChoice("Ask Mango to give the fish back", false, "Nobody wants that. Really, nobody. New fish was the right idea.")
        ],
        RealLife = "Many parcels are weighed again on the way. When the weight suddenly drops, something fell out or somebody took it. So keep a photo and the weight of your parcel before you send it."
    };

    public static readonly DetectiveCase VanishedBook = new()
    {
        Title = "The book that vanished",
        Customer = "Oscar",
        Story = "Day 30! You have looked for my cookbook for weeks. I can only cook toast!",
        Item = "Paper cookbook",
        City = "Paris",
        Address = "House 2, green door",
        Weight = "0.9 kg",
        LastWeight = "0.9 kg",
        Scans =
        [
            new CaseScan(1, "10:30", "Phnom Penh", "Picked up"),
            new CaseScan(1, "17:55", "Export hub", "Arrived"),
            new CaseScan(2, "00:20", "Export hub", "Ready to fly")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"Everybody looked everywhere, and nobody found a thing. And I am so tired of toast.\"",
            [ParcelCheck.Courier] = "\"We emptied all the trucks and called every depot. No cookbook, only an old sandwich.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel.",
            [ParcelCheck.Shelves] = "We looked on every shelf, and in every box without a label. It is not here.",
            [ParcelCheck.Weight] = "0.9 kg at the last scan, the same as at the start. Nobody opened it there.",
            [ParcelCheck.Customs] = "\"It never came to us, in Phnom Penh or in Paris. We checked both.\""
        },
        Fate = ParcelFate.Lost,
        Found = "Everybody looked everywhere, and there is no trace. It is hard to say, but this parcel is really lost.",
        Helps =
        [
            new HelpChoice("Say sorry and help Oscar get the money back", true, "Oscar was sad, but the money came fast. There is a new cookbook now, and even the toast is better."),
            new HelpChoice("Look for one more year", false, "Oscar ate 365 more toasts. After a full search, an honest answer and the money back are better."),
            new HelpChoice("Say that there never was a parcel", false, "Oscar has the receipt. Oscar also has claws. Be honest and help to get the money back.")
        ],
        RealLife = "Sometimes nobody finds the parcel. After the search, the sender can ask for money back. Keep the receipt, because you must show what it cost. The rules depend on the company and the service."
    };

    public static readonly DetectiveCase QuietBell = new()
    {
        Title = "The quiet bell",
        Customer = "Milo",
        Story = "\"Delivered\", they say. But my bicycle has no bell, so I have to shout \"ding\" at everybody!",
        Item = "Bicycle bell",
        City = "Sydney",
        Address = "House 6, green door",
        Weight = "0.2 kg",
        LastWeight = "0.2 kg",
        Scans =
        [
            new CaseScan(1, "12:10", "Phnom Penh", "Picked up"),
            new CaseScan(1, "18:25", "Export hub", "Ready to fly"),
            new CaseScan(3, "14:00", "Sydney customs", "Cleared"),
            new CaseScan(4, "15:35", "Milo's street", "Delivered")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"I was at work that day. In the evening there was a paper on my door, but the wind was faster than me.\"",
            [ParcelCheck.Courier] = "\"Nobody was home at number 6, so I rang next door. A very kind cat with a teapot opened.\"",
            [ParcelCheck.Photo] = "A green door with a 6. That is the right door! But there is no parcel, only a small card.",
            [ParcelCheck.Shelves] = "Nothing here. The courier took it out on day 4 and came back with an empty bag.",
            [ParcelCheck.Weight] = "0.2 kg at every scan. It also said \"ding\" on the scale.",
            [ParcelCheck.Customs] = "\"We cleared it on day 3. We rang it only once. OK, twice.\""
        },
        Photo = new DoorPhoto("green", "6", HasParcel: false),
        Fate = ParcelFate.OtherHouse,
        Found = "Nobody was home, so the courier left the bell with the neighbour. The card at the door said so, but the wind took it.",
        Helps =
        [
            new HelpChoice("Tell Milo to ring next door", true, "Milo went next door, got the bell and a cup of tea, and made a new friend. Ding!"),
            new HelpChoice("Call the police", false, "The police found a neighbour, a teapot and a bell. Nobody was arrested. Milo only had to ring next door."),
            new HelpChoice("Send a second bell", false, "Now Milo has two bells, and the street is twice as loud. The first one was just next door.")
        ],
        RealLife = "When nobody is home, some couriers leave the parcel with a neighbour and a card at the door. So look for a card first, and then ask next door."
    };

    public static readonly DetectiveCase TravellingHat = new()
    {
        Title = "The hat on holiday",
        Customer = "Luna",
        Story = "Summer is here, and my sun hat is not. My ears are already red!",
        Item = "Sun hat",
        City = "Sydney",
        Address = "House 8, blue door",
        Weight = "0.3 kg",
        LastWeight = "0.3 kg",
        Scans =
        [
            new CaseScan(1, "08:30", "Phnom Penh", "Picked up"),
            new CaseScan(1, "16:45", "Export hub", "Ready to fly"),
            new CaseScan(3, "09:15", "Paris depot", "Arrived")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"My address is right, I checked it three times. I live in Sydney, near the beach.\"",
            [ParcelCheck.Courier] = "\"I am the courier in Sydney, and I have nothing for Luna. No hat came with the plane.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "The Paris depot has a box with a label for Sydney. The label is fine. The city is not.",
            [ParcelCheck.Weight] = "0.3 kg at every scan. The hat is still inside, and enjoys the view.",
            [ParcelCheck.Customs] = "\"Customs in Sydney here. We have no hat, but we would like one. It is hot.\""
        },
        Shelf = ShelfState.OtherCity,
        Fate = ParcelFate.WrongWay,
        Found = "The hat should be in Sydney, but it took the plane to Paris. It saw the Eiffel Tower before Luna did.",
        Helps =
        [
            new HelpChoice("Put it on the next plane to Sydney and tell Luna", true, "The hat landed in Sydney three days later. Luna's ears say thank you."),
            new HelpChoice("Tell Luna to get it in Paris", false, "Luna liked the idea. Your boss did not. The next plane to Sydney was much cheaper."),
            new HelpChoice("Send it back to Phnom Penh to start again", false, "It worked, but the hat needed two more weeks. There is also a plane from Paris to Sydney.")
        ],
        RealLife = "The tracking can show this mistake early. A scan in a city that is not on the way is a clear sign that the parcel took a wrong turn."
    };

    public static readonly DetectiveCase TwinStreets = new()
    {
        Title = "The twin streets",
        Customer = "Poppy",
        Story = "The app says \"Delivered\", but my flowers still live in a shoe!",
        Item = "Flower pot",
        City = "Paris",
        Address = "9 Rose Lane, red door",
        Weight = "1.8 kg",
        LastWeight = "1.8 kg",
        Scans =
        [
            new CaseScan(1, "09:25", "Phnom Penh", "Picked up"),
            new CaseScan(1, "18:10", "Export hub", "Ready to fly"),
            new CaseScan(4, "09:00", "Paris customs", "Cleared"),
            new CaseScan(5, "13:20", "9 Rose Street", "Delivered")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"There is a Rose Street too, just around the corner. We always get their pizza. I never complain about that.\"",
            [ParcelCheck.Courier] = "\"Number 9, red door, roses everywhere. What could go wrong?\"",
            [ParcelCheck.Photo] = "A red door with a 9 and the parcel. It looks right, but Poppy has never seen this doormat.",
            [ParcelCheck.Shelves] = "Nothing here. The courier took the parcel out on day 5.",
            [ParcelCheck.Weight] = "1.8 kg at every scan. The pot is still in one piece.",
            [ParcelCheck.Customs] = "\"We cleared it on day 4. It was empty, we checked. Twice.\""
        },
        Photo = new DoorPhoto("red", "9", HasParcel: true),
        Fate = ParcelFate.OtherHouse,
        Found = "The parcel went to 9 Rose Street, but Poppy lives at 9 Rose Lane. Same number, same red door, wrong street.",
        Helps =
        [
            new HelpChoice("Send the courier to 9 Rose Street to get it", true, "The courier got the pot back and took it to Rose Lane. The flowers moved out of the shoe the same day."),
            new HelpChoice("Ask Poppy to move to Rose Street", false, "Poppy likes the pizza there, but not that much. The courier only had to go around the corner."),
            new HelpChoice("Say that the photo proves everything", false, "The photo proves that somebody has a nice red door. It is not Poppy's. The courier should get the pot back.")
        ],
        RealLife = "Streets with similar names are easy to mix up. A complete address with the postal code helps the courier to find the right one."
    };

    public static readonly DetectiveCase OldAddress = new()
    {
        Title = "The barefoot move",
        Customer = "Hugo",
        Story = "\"Delivered\" again! And I am still walking on cold floors without socks.",
        Item = "Wool socks",
        City = "Sydney",
        Address = "House 2, blue door",
        Weight = "0.2 kg",
        LastWeight = "0.2 kg",
        Scans =
        [
            new CaseScan(1, "11:05", "Phnom Penh", "Picked up"),
            new CaseScan(1, "17:40", "Export hub", "Ready to fly"),
            new CaseScan(3, "12:30", "Sydney customs", "Cleared"),
            new CaseScan(4, "10:10", "Front door", "Delivered")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"I moved to number 2 last month. New house, new door, same cold feet.\"",
            [ParcelCheck.Courier] = "\"I went to number 12, as the label says. Somebody opened, smiled and took it.\"",
            [ParcelCheck.Photo] = "The photo shows the parcel at a yellow door with a 12.",
            [ParcelCheck.Shelves] = "Nothing here. The courier took the parcel out on day 4.",
            [ParcelCheck.Weight] = "0.2 kg at every scan. Two socks, as it should be.",
            [ParcelCheck.Customs] = "\"We cleared it on day 3. Nice pattern.\""
        },
        Photo = new DoorPhoto("yellow", "12", HasParcel: true),
        Fate = ParcelFate.OtherHouse,
        Found = "Hugo moved, but the shop still had the old address. Now somebody at number 12 has warm feet.",
        Helps =
        [
            new HelpChoice("Get it back from number 12 and correct the address", true, "The socks came one day later, and the shop knows the new address now. Hugo dances on the cold floor."),
            new HelpChoice("Tell Hugo to move back", false, "Hugo already unpacked forty boxes. It is easier to move two socks than one cat."),
            new HelpChoice("Send new socks to the same address", false, "Number 12 says thank you for the second pair. The address must be corrected first.")
        ],
        RealLife = "Online shops remember your old address. After you move, change it in every shop. Many post offices can also send your mail on to the new address."
    };

    public static readonly DetectiveCase Boomerang = new()
    {
        Title = "The boomerang",
        Customer = "Ziggy",
        Story = "My parcel was already in Sydney. Then it changed its mind!",
        Item = "Boomerang",
        City = "Sydney",
        Address = "House 11, red door",
        Weight = "0.4 kg",
        LastWeight = "0.4 kg",
        Scans =
        [
            new CaseScan(1, "08:15", "Phnom Penh", "Picked up"),
            new CaseScan(1, "19:20", "Export hub", "Ready to fly"),
            new CaseScan(3, "10:40", "Sydney depot", "Arrived"),
            new CaseScan(6, "07:50", "Phnom Penh", "Arrived")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"I did not send it back! Nobody asked me anything. I was waiting at the door with a helmet.\"",
            [ParcelCheck.Courier] = "\"Oh no. I put it in the cage for returns. It was Monday, and I had no coffee.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "It is here in Phnom Penh, with a good label for Sydney. It looks a little tired.",
            [ParcelCheck.Weight] = "0.4 kg at every scan. It flew a lot and lost nothing.",
            [ParcelCheck.Customs] = "\"Sydney here. It came in on day 3 and left again on day 5. We waved.\""
        },
        Shelf = ShelfState.OtherCity,
        Fate = ParcelFate.WrongWay,
        Found = "Somebody put it with the returns, so it flew all the way home. To be fair, that is what a boomerang does.",
        Helps =
        [
            new HelpChoice("Send it to Sydney again for free and tell Ziggy", true, "It landed in Sydney and stayed there this time. Ziggy threw it once. Now it is on the roof."),
            new HelpChoice("Throw it really hard in the direction of Sydney", false, "It came back. Of course it came back. A plane is better."),
            new HelpChoice("Ask Ziggy to pay for a second trip", false, "Ziggy did nothing wrong, and is very angry now. It was our mistake, so the new trip should be free.")
        ],
        RealLife = "Sometimes a parcel goes into the returns by mistake, and then the tracking shows it travelling backwards. Contact the company quickly when you see that."
    };

    public static readonly DetectiveCase WrongBag = new()
    {
        Title = "One too many",
        Customer = "Mimi",
        Story = "No snow globe yet! How can I make snow without my snow globe?",
        Item = "Snow globe",
        City = "Tokyo",
        Address = "House 10, white door",
        Weight = "1.1 kg",
        LastWeight = "1.1 kg",
        Scans =
        [
            new CaseScan(1, "10:50", "Phnom Penh", "Picked up"),
            new CaseScan(1, "16:30", "Export hub", "Arrived"),
            new CaseScan(1, "20:15", "Export hub", "Put in a big bag")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"I have checked the mailbox ten times today. It is a very small mailbox, but I am hopeful.\"",
            [ParcelCheck.Courier] = "\"The bag for Tokyo arrived with nine parcels. My list says ten. I can count to ten, I have toes.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "The bag for Tokyo left on time. The bag for Paris left too, and nobody could close it.",
            [ParcelCheck.Weight] = "1.1 kg at the last scan. Funny: the bag for Paris was exactly 1.1 kg too heavy.",
            [ParcelCheck.Customs] = "\"Tokyo here. Ten on the list, nine in the bag. We do not like that.\""
        },
        Fate = ParcelFate.WrongWay,
        Found = "It went into the bag for Paris. One wrong throw, and now it snows in France.",
        Helps =
        [
            new HelpChoice("Ask Paris to open the bag and send it to Tokyo", true, "Paris found it on top of the bag and sent it on. Mimi makes snow every evening now."),
            new HelpChoice("Wait until somebody in Paris finds it", false, "Somebody did, after two weeks, and played with it for one more. One call to Paris was faster."),
            new HelpChoice("Send Mimi a photo of snow", false, "Mimi shook the phone. Nothing happened. Paris still has the real one.")
        ],
        RealLife = "Small parcels travel together in big bags. When one goes into the wrong bag, the numbers do not match. That is why hubs scan and count so much."
    };

    public static readonly DetectiveCase WetLabel = new()
    {
        Title = "The rainy day",
        Customer = "Nori",
        Story = "I ordered an umbrella. It has rained for a week, and I look like a mop!",
        Item = "Umbrella",
        City = "Paris",
        Address = "House 14, green door",
        Weight = "0.7 kg",
        LastWeight = "0.7 kg",
        Scans =
        [
            new CaseScan(1, "15:45", "Phnom Penh", "Picked up"),
            new CaseScan(1, "18:30", "Export hub", "Arrived"),
            new CaseScan(1, "20:05", "Export hub", "On the sorting belt")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"The shop is very small and sweet. They write every address by hand, with real ink.\"",
            [ParcelCheck.Courier] = "\"It rained so hard at the pick-up that even the fish went home. Everything got wet.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "One box has a big blue spot where the address was. It is still a bit wet.",
            [ParcelCheck.Weight] = "0.7 kg, the same as at the start. The umbrella is inside, where it is dry.",
            [ParcelCheck.Customs] = "\"It never came to us. We would remember an umbrella. We need one.\""
        },
        Shelf = ShelfState.NoLabel,
        Fate = ParcelFate.NoLabel,
        Found = "The rain washed the address away. The umbrella kept itself dry, but not its own label.",
        Helps =
        [
            new HelpChoice("Ask the shop for the address and print a new label", true, "The printed label survived the next storm, and so did Nori. The mop look is over."),
            new HelpChoice("Dry the box and hope that the address comes back", false, "The box is dry now, and the blue spot is a dry blue spot. The shop still knew the address."),
            new HelpChoice("Guess the address from the spot", false, "It looked a bit like \"Peru\". It was not Peru. The shop had the right address all the time.")
        ],
        RealLife = "Rain can make a handwritten address impossible to read. Use a printed label or a waterproof pen. But no shiny tape over the barcode, because the scanner may not read it."
    };

    public static readonly DetectiveCase ShinyPaper = new()
    {
        Title = "The shiny present",
        Customer = "Olive",
        Story = "My cousin sent me a board game. I already invited everybody, and now we only have snacks!",
        Item = "Board game",
        City = "Sydney",
        Address = "House 15, yellow door",
        Weight = "1.3 kg",
        LastWeight = "1.3 kg",
        Scans =
        [
            new CaseScan(1, "12:35", "Phnom Penh", "Picked up"),
            new CaseScan(1, "17:15", "Export hub", "Arrived"),
            new CaseScan(1, "19:50", "Export hub", "The machine cannot read it")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"My cousin packs everything in shiny gift paper. So pretty! Nothing sticks to it, not even me.\"",
            [ParcelCheck.Courier] = "\"Strange, one of my other parcels had two labels today. I thought it was a special offer.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "A very shiny box without an address. It rattles when we shake it. We shook it three times.",
            [ParcelCheck.Weight] = "1.3 kg, the same as at the start. All the pieces are still inside.",
            [ParcelCheck.Customs] = "\"It never came to us. What a pity, we have a table and four chairs.\""
        },
        Shelf = ShelfState.NoLabel,
        Fate = ParcelFate.NoLabel,
        Found = "The label slid off the shiny paper and stuck to another parcel. So one parcel had two names, and one had none.",
        Helps =
        [
            new HelpChoice("Take the extra label back and pack it in a plain box", true, "The game arrived just in time for the party. Olive lost every round, but the snacks were good."),
            new HelpChoice("Open it and play one round", false, "Your team played until midnight. Great game! But Olive's friends are still waiting. It needs its label back."),
            new HelpChoice("Send both parcels to the same address", false, "Now Olive has somebody else's rice cooker and no game. Each parcel needs its own label.")
        ],
        RealLife = "Gift paper on the outside is pretty, but it tears easily, and labels do not stick well to shiny paper. Put the present in a plain box."
    };

    public static readonly DetectiveCase UnpaidTax = new()
    {
        Title = "The strange message",
        Customer = "Leo",
        Story = "My headphones are stuck somewhere, and my neighbour has started to sing!",
        Item = "Headphones",
        City = "Paris",
        Address = "House 16, blue door",
        Weight = "0.5 kg",
        LastWeight = "0.5 kg",
        Scans =
        [
            new CaseScan(1, "09:55", "Phnom Penh", "Picked up"),
            new CaseScan(1, "18:05", "Export hub", "Ready to fly"),
            new CaseScan(3, "08:45", "Paris airport", "Landed")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"I only got a message that I must pay something. I thought it was a trick, and I am a smart cat.\"",
            [ParcelCheck.Courier] = "\"I asked for it at the airport. They said: not yet, something is not paid.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "It never came to our depot. Its place on the shelf is still free.",
            [ParcelCheck.Weight] = "0.5 kg at the start and 0.5 kg at the airport. Nothing is missing.",
            [ParcelCheck.Customs] = "\"It is here! The import tax is not paid yet. We sent a message, but Leo is too smart for us.\""
        },
        Fate = ParcelFate.AtCustoms,
        Found = "The message was real this time. The headphones wait at customs until the import tax is paid.",
        Helps =
        [
            new HelpChoice("Check that the message is real and help Leo to pay", true, "You checked the tracking number on the official website, and Leo paid there. Now the neighbour can sing all day."),
            new HelpChoice("Tell Leo to click on every link, just in case", false, "Leo clicked. Now Leo owns four magazines and a boat. Check on the official website first!"),
            new HelpChoice("Tell customs to send the bill to the neighbour", false, "The neighbour sang even louder. The tax belongs to the headphones, and the headphones belong to Leo.")
        ],
        RealLife = "Import tax is often paid before the delivery. But there are fake messages too! Check your tracking number on the official website before you pay anything."
    };

    public static readonly DetectiveCase SeedCheck = new()
    {
        Title = "The giant flower",
        Customer = "Daisy",
        Story = "I want to grow a giant sunflower and sleep under it. But my seeds are not here!",
        Item = "Flower seeds",
        City = "Sydney",
        Address = "House 17, white door",
        Weight = "0.1 kg",
        LastWeight = "0.1 kg",
        Scans =
        [
            new CaseScan(1, "10:20", "Phnom Penh", "Picked up"),
            new CaseScan(1, "16:55", "Export hub", "Ready to fly"),
            new CaseScan(3, "07:30", "Sydney airport", "Landed")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"I already dug a hole. A big one. My neighbour fell into it, so please hurry.\"",
            [ParcelCheck.Courier] = "\"They did not give it to me at the airport. They looked at the box with a very big magnifying glass.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "It never came to our depot. We have some soil ready, just in case.",
            [ParcelCheck.Weight] = "0.1 kg at every scan. Seeds are small, but they have big dreams.",
            [ParcelCheck.Customs] = "\"It is here. Seeds need a special check in Australia, and a paper is missing.\""
        },
        Fate = ParcelFate.AtCustoms,
        Found = "Seeds can bring insects and plant diseases into a country. So they wait at customs for a check and a missing paper.",
        Helps =
        [
            new HelpChoice("Ask which paper is missing and send it", true, "The paper came, the check went well, and the seeds were free. The sunflower is taller than the house now."),
            new HelpChoice("Write \"not seeds\" on the form", false, "It rattled like seeds. It looked like seeds. Officer Cat was not amused. The missing paper was the right way."),
            new HelpChoice("Ask customs to plant them at the airport", false, "Customs said no, but they did smile. They still need the missing paper.")
        ],
        RealLife = "Seeds, plants and food can carry insects or diseases, so many countries check them. Australia is very strict: most seeds need a plant health certificate, and some cannot come by mail at all. Look at the rules first."
    };

    public static readonly DetectiveCase CheapWatch = new()
    {
        Title = "The one-dollar watch",
        Customer = "Rocky",
        Story = "My new watch is late. I can't even say how late, because I have no watch!",
        Item = "Silver watch",
        City = "Tokyo",
        Address = "House 18, red door",
        Weight = "0.3 kg",
        LastWeight = "0.3 kg",
        Scans =
        [
            new CaseScan(1, "13:10", "Phnom Penh", "Picked up"),
            new CaseScan(1, "19:35", "Export hub", "Ready to fly"),
            new CaseScan(3, "09:05", "Tokyo airport", "Landed")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"My friend wrote a very small price on the form, to be nice to me. That is nice, right?\"",
            [ParcelCheck.Courier] = "\"The airport did not give it to me. They were all standing around one small box.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "It never came to our depot. We are waiting too, and we do have a clock.",
            [ParcelCheck.Weight] = "0.3 kg at the start and 0.3 kg at the airport. It also goes \"tick\".",
            [ParcelCheck.Customs] = "\"It is here. The form says \"gift, 1 dollar\". It is a silver watch. We were not born yesterday.\""
        },
        Fate = ParcelFate.AtCustoms,
        Found = "The price on the form was not true, so customs keeps the watch until it knows the real value.",
        Helps =
        [
            new HelpChoice("Send the invoice with the real price", true, "Customs corrected the value, Rocky paid the right tax, and the watch came. Rocky is on time now. Almost."),
            new HelpChoice("Say that it is a really bad watch", false, "Officer Cat looked at the watch, and then at you, for a long time. Only the real invoice helps."),
            new HelpChoice("Write \"gift\" in bigger letters", false, "Now it is a big gift with a wrong price. A gift needs the real value too.")
        ],
        RealLife = "The value on the customs form must be true, also for a gift. Customs can check it, and a wrong value can mean a long delay or a fine."
    };

    public static readonly DetectiveCase CookieCrime = new()
    {
        Title = "The cookie crime",
        Customer = "Toto",
        Story = "I baked cookies for my best friend. Where are they? They had little hearts on them!",
        Item = "Butter cookies",
        City = "Paris",
        Address = "House 19, yellow door",
        Weight = "0.8 kg",
        LastWeight = "0.2 kg",
        Scans =
        [
            new CaseScan(1, "14:25", "Phnom Penh", "Picked up"),
            new CaseScan(1, "17:50", "Export hub", "Arrived"),
            new CaseScan(1, "22:30", "Night warehouse", "On the shelf")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"I wrote COOKIES on the box in big letters, so that everybody would be careful.\"",
            [ParcelCheck.Courier] = "\"Biscuit worked last night. I said good morning, and Biscuit said: what cookies?\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "An open box, a few crumbs, and two eyes in the dark.",
            [ParcelCheck.Weight] = "0.8 kg at the start, but only 0.2 kg now. Cookies do not evaporate.",
            [ParcelCheck.Customs] = "\"No cookies came to us. We had tea ready and everything.\""
        },
        Shelf = ShelfState.OpenBox,
        Fate = ParcelFate.TakenByCat,
        Thief = new CatThief("Biscuit", "bakes cookies for everybody now."),
        Found = "Biscuit read the word on the box and was very careful. Careful not to leave any.",
        Helps =
        [
            new HelpChoice("Say sorry and send new cookies in a plain box", true, "The new cookies arrived with all their hearts. Nobody in the warehouse knew what was inside."),
            new HelpChoice("Write DO NOT EAT on the next box", false, "That is like a menu with a red light. Biscuit was back in five minutes. A plain box is better."),
            new HelpChoice("Send the crumbs, because it is the thought that counts", false, "Toto's friend got eleven crumbs and half a heart. New cookies were the right idea.")
        ],
        RealLife = "A plain box is safer. Do not show on the outside that something tasty or expensive is inside."
    };

    public static readonly DetectiveCase HeavyBox = new()
    {
        Title = "The heavy box",
        Customer = "Pearl",
        Story = "It is only a cushion! How can a cushion be too heavy for your machine?",
        Item = "Silk cushion",
        City = "Sydney",
        Address = "House 20, green door",
        Weight = "0.9 kg",
        LastWeight = "5.4 kg",
        Scans =
        [
            new CaseScan(1, "11:40", "Phnom Penh", "Picked up"),
            new CaseScan(1, "16:20", "Export hub", "Arrived"),
            new CaseScan(2, "08:05", "Export hub", "Too heavy for the belt")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"It is the softest cushion in the world. Everybody who touches it falls asleep.\"",
            [ParcelCheck.Courier] = "\"Tofu wanted to take a short nap yesterday. Nobody has seen Tofu since then.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel yet.",
            [ParcelCheck.Shelves] = "An open box and two sleepy eyes. Something in there says \"purr\".",
            [ParcelCheck.Weight] = "0.9 kg at the start, but 5.4 kg now. Cushions do not grow.",
            [ParcelCheck.Customs] = "\"It never came to us. But we heard something snore.\""
        },
        Shelf = ShelfState.OpenBox,
        Fate = ParcelFate.TakenByCat,
        Thief = new CatThief("Tofu", "must sleep on the hard floor for one week."),
        Found = "Tofu found the cushion first, climbed into the box and slept there all night. That is the other 4.5 kg.",
        Helps =
        [
            new HelpChoice("Wake Tofu up, clean the cushion and send it", true, "It took three cats and one tin of fish to wake Tofu up. Pearl got the cushion, and only two cat hairs."),
            new HelpChoice("Send the box with Tofu inside", false, "Pearl got a cushion with a cat on it, and is very happy. But we need Tofu back on Monday."),
            new HelpChoice("Wait until Tofu wakes up", false, "Cats sleep more than half of the day. You waited. Pearl waited. Just wake Tofu up!")
        ],
        RealLife = "Large hubs weigh and measure parcels. When a parcel is much heavier than the sender said, somebody looks at it, and the sender may have to pay more."
    };

    public static readonly DetectiveCase FlyingKite = new()
    {
        Title = "The kite that flew away",
        Customer = "Maple",
        Story = "Day 40! It was a windy spring, and I had no kite. Now even the wind is gone!",
        Item = "Paper kite",
        City = "Tokyo",
        Address = "House 21, blue door",
        Weight = "0.5 kg",
        LastWeight = "0.5 kg",
        Scans =
        [
            new CaseScan(1, "08:40", "Phnom Penh", "Picked up"),
            new CaseScan(1, "15:55", "Export hub", "Arrived"),
            new CaseScan(1, "21:10", "Export hub", "On the truck to the airport")
        ],
        Clues = new Dictionary<ParcelCheck, string>
        {
            [ParcelCheck.Customer] = "\"You always say \"we are still looking\". After 40 days, please just tell me the truth.\"",
            [ParcelCheck.Courier] = "\"The back door of the truck opened on the road, in a storm. We went back and looked for hours.\"",
            [ParcelCheck.Photo] = "There is no delivery photo. Nobody delivered this parcel.",
            [ParcelCheck.Shelves] = "It is not on any shelf, and not with the boxes without a label. The airport never saw it.",
            [ParcelCheck.Weight] = "0.5 kg at the hub. That was its last time on a scale. Light things fly far.",
            [ParcelCheck.Customs] = "\"It never came to us, in Phnom Penh or in Tokyo. We checked both.\""
        },
        Fate = ParcelFate.Lost,
        Found = "The kite flew away before the plane did. Everybody looked for weeks, but this parcel is really lost.",
        Helps =
        [
            new HelpChoice("Tell Maple the truth and help to get the money back", true, "It was a sad call, but an honest one. Maple bought a new kite, and the wind came back too."),
            new HelpChoice("Say \"we are still looking\" for another 40 days", false, "Maple can count to 80. Maple is not happy. The truth and the money back are better."),
            new HelpChoice("Say that it was delivered by air", false, "Funny, but Maple did not laugh. Tell the truth and help to get the money back.")
        ],
        RealLife = "When a parcel is lost, the company often pays only up to a fixed amount. For something expensive, ask about extra insurance before you send it."
    };

    public static readonly IReadOnlyList<DetectiveCase> All =
    [
        ColdPaws, NoName, LonelyDuck, SilentTrumpet, LightBox, VanishedBook, QuietBell, TravellingHat,
        TwinStreets, OldAddress, Boomerang, WrongBag, WetLabel, ShinyPaper,
        UnpaidTax, SeedCheck, CheapWatch, CookieCrime, HeavyBox, FlyingKite
    ];
}
