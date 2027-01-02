# Parcel Journey

Ever wondered why your parcel is late? This small game explains it: help Num Num the cat deliver parcels from Phnom Penh to Tokyo, Sydney and Paris, and solve the problems on the way.

**Try it:** https://vorleaksom.github.io/parcel-journey/

## How it works

- Choose what to send, how to pack it, and Standard or Express delivery.
- The parcel moves through six steps: order, pick-up, export hub, flight, customs and delivery.
- Each packing mistake brings its own problem: a thin box gets damaged, a vague description is stopped at customs, and a short address makes the delivery fail.
- Every journey also has at least one surprise, such as a storm or a tax bill. Some depend on the item: only headphones have a battery.
- At the export hub, two small games take turns in each city. Sort the parcels on the belt by country before they fall off, or pack them into boxes without going over 10 kg. You can skip both.
- During the flight, move the plane to catch coins and stay away from the storms.
- After each choice, a short tip explains what happens in real life.
- Each choice changes the delivery time, the cost and how happy the customer is. The result is one to three stars, and you can copy it to challenge a friend.
- A world map shows where Num Num can fly. Good deliveries open new cities, each with its own problems, sticker and customs fact.
- Every journey hides one surprise box. Find it and tap it, and collect all eight stickers to get a golden suit that coins cannot buy.
- Dress Num Num for the journey. Three items are free, and stars, the small games, surprise boxes, solved cases, new words and badges earn coins for the others, such as heart glasses, a traditional Khmer hat or a superhero cape.
- Seven badges give you a reason to play again, such as meeting every problem.

## Solve a case

Help Detective Cat with real SQL queries. There are hints for beginners.

- **The missing parcel:** parcel 42 never arrived. Look into it, follow its scans and name the thief. This case teaches `SELECT`, `WHERE` and `AND`.
- **The wrong house:** Miso ordered slippers and got a trumpet. Bring three tables together and find the courier who mixed up the houses. This case teaches `JOIN`.

## Guess the word

Each parcel hides one of 100 words from logistics and customs. Read the meaning and spell the word to open the parcel. A new word gives up to three coins, and a wrong guess never takes coins away.

## Learn customs

A short introduction to customs, told as the trip of one parcel in five pictures. Turn the cards to learn the customs words, switch between DAP and DDP to see who pays the import tax, prepare the documents for three shipments and take a small quiz.

## Customs tools

- **Description checker:** finds descriptions that are too vague for customs, such as "gift" or "spare parts".
- **Import cost estimate:** calculates duty and tax, and shows each step.

The learning page and the tools are based on public customs guidance. They are a simple guide, not official advice.

The game uses made-up data. There is no server: the C# code runs in the browser, and so does the small SQLite database for the cases. Your badges, stickers and coins are saved only in your own browser.

The game has a light and a dark theme. It follows your computer until you choose one with the button in the menu.

You can install the game on your phone or computer from the browser menu. It also works offline after the first visit.

Sounds are off until you turn them on. They are made in code with the Web Audio API, so there are no audio files.

## Built with

- C# and .NET 10
- Blazor WebAssembly
- SQLite in the browser with [sql.js](https://github.com/sql-js/sql.js) (MIT license)
- NUnit
- GitHub Actions and GitHub Pages

I used Claude Code to help me build it.

## Project structure

| Folder | What is inside |
|---|---|
| `src/ParcelJourney.Core` | The rules of the journey and the customs tools, without any user interface |
| `src/ParcelJourney.Web` | The Blazor pages |
| `tests/ParcelJourney.Tests` | Unit tests for the rules |

## Run it on your computer

You need the .NET 10 SDK.

```bash
dotnet run --project src/ParcelJourney.Web
dotnet test
```
