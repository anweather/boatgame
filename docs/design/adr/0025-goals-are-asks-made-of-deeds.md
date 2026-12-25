# D25. Goals are asks made of deeds, and coins pay for them (2026-11-23)

**Status:** Accepted by the user, 2026-11-23; amended by the user's ruling on the loop's pace, 2026-11-25 (K17, below), by the owner's ruling "Pay on delivery, and more jobs nearby", 2026-11-25 (K29, below), and by the curator on what a fetch pays, 2026-12-22, to be confirmed by the user (below). The money is **metal coins** in bronze, silver and gold, ten of each to the next (the user, 2026-11-23), not cowrie shells; every sum is counted in bronze (`Coins`). First proposed (the user, 2026-11-23: "Define a set of gameplay primitives and then build goals from these.
It could be something like a quest - go get me 10 doodads. But then that also means we need some currency or quest
reward. Then a reason to have currency, so a shop or paying crew on a boat. And a place to store currency.")

- **Decision:**
  - The game's modules report **deeds**, plain facts (got, gave, reached, sighted, charted, caught, raised, hunted,
    escaped, weathered, sounded; who, what, where, how many, when). They never know what asks there are.
  - An **ask** is a list of **steps** that count deeds, in order or not, by a time or not, and a **reward**:
    coins, goods, **standing** with the asker's island, sometimes an **unlock** (a verse, chart copies, a part).
  - Each place's **board** offers three asks a day from the seed, the place and the day (D2): no rolls, the same
    for every machine. Asks come in **kinds** (fetch, carry, ferry, find, chart, catch, raise, hunt, race, supply,
    sound, weather); a new kind is a new class.
  - The money is the **coin**. It is kept in a **purse** (on a player; half lost when washed up), the ship's
    **strongbox** (goes down with the ship and lies in its wreck) or the village's **chest** (safe).
  - Coins are earned by asks, selling at **stalls**, salvage and treasure, and spent on **hirelings'** wages,
    goods the village can't make, charts and verses, repairs, and the village's growth. A stall pays little for
    what its island has plenty of and much for what it lacks, and less for each unit of a **glut**, which wears off
    over days: carrying goods between unlike islands is the trade.
  - All of it is the **goals** module (`Scripts/Goals/`), plain C# in the core, using only the world module.
- **Why:** after the first crossing nothing asks anything of the player (ROADMAP: "anything to do after
  arriving"). Deeds keep the coupling one way (D22): the sea, the boats and the land stay as they are and only
  report. The purse/strongbox/chest split makes where you keep your coins a choice with a risk, from rules the
  game already has (washing up loses half, B57; wrecks stay where they sink, IDEAS.md).
- **Reopen if:** asks feel like chores rather than reasons to sail (then fewer, bigger, story-led asks); money
  swamps the village's own making (D6), i.e. buying replaces building; players hoard coins with nothing to spend
  them on.
- **Amended (2026-11-25, K17): the asks run on minutes of play and pay by the minute.** The user, on the loop's pace
  ("seems way too slow"): (1) deadlines and spoiling run in minutes of play, not game days: fresh fish keep about 90
  minutes; (2) a job pays by the time it takes in the slowest boat that can do it, about one bronze a minute, and far
  work only the ship can do pays about four times the rate. So:
  - **Every time in the goals module is seconds of play** (the world's clock), and a board's day is the game's day (20
    minutes of play, `AskPace.dayMinutes`); before, its day was 86,400 seconds, so "tomorrow" was 24 hours of play.
  - **Deadlines:** a feast waits as long as its fish keep (90 minutes); a ferry's deadline is its crossing twice over
    in the slowest boat that can make it and 10 minutes more; a race's the way there and back in that boat and 15% more.
    Other asks have none. Fish spoil after 90 minutes of play, glow moss after 270, lantern caps after 180 (`Goods`).
  - **Pay:** each kind's share of the trip (one way for a carry or a fetch, twice for a find or a ferry, half for a
    supply) is paid at a bronze a minute of the slowest boat that can sail it (the raft to 8 km at 1.7 m/s, the canoe
    to 25 km at 2.6 m/s, the ship beyond at 4.8 m/s), and the ship's work at four times that (`AskPace`); before, 6
    bronze a km whatever the boat. Every number is a setting.
  - **Reopen if:** crews earn too fast or too slow for the boats (the canoe and the ship's price, D34), or a job past
    the canoe's reach is never offered (the boards ask only about the six nearest islands).
- **Amended (2026-11-25, K29): pay on delivery, and more jobs nearby.** The owner, on K09's timed crew (the canoe at 2.1
  to 4.2 hours, the ship at 6.6 h, 21 h and never, a paid job about every hour against the reference's 2 h, 7 h and 25
  minutes): "Pay on delivery, and more jobs nearby". So:
  - **A carry or a ferry is paid where it is delivered** (`Ask.onDelivery`, `Ask.PaysAt`; `AskPace.onDelivery`), not
    back at the asker's place: the coins still come from the asker's chest (the closed economy, K22), sent with the
    parcel or the passenger. Before, "pays once, only at the asker's place" held for every kind; it still does for the
    rest. Carries and ferries go only where people live (`IAskWorld.Peopled`), so the far end has a board of its own and
    a voyage out chains into an ask there, or back.
  - **Standing:** the asker's standing as before; the place it was delivered to gains `deliveredStanding` (1) too.
  - **More asks nearby:** each board offers, after its three, `nearAsks` (3) more lying within a raft's reach of it
    (`nearKm`, 8 km): gathering on its own shore (a new kind, **gather**: "gather us six coconut from our own shore",
    paid the goods' worth and the minutes gathering them, `gatherMinutes`), a feast's catch, a fetch or a carry near by
    (`Archetype.Near`). A board asks about the `nearMost` (12, was 6) places nearest it. The first three asks are as
    before.
  - **Reopen if:** the near asks feel like chores (then fewer, or only at home); a carry paid far from its asker feels
    wrong (then pay half at each end); a chain of asks keeps a crew from ever going home.
- **Amended (the curator, 2026-12-22, after the study; to be confirmed by the user; #1658): a fetch pays for the way, and for the
  goods no more than the asker's own market charges.** In the study of the evenings to the ship 22% of the coins jobs paid were
  for goods the asker's own market sold: a city paid 110 for cider its stall sold for 8. So:
  - The goods' part of a fetch's pay is their worth and a half, as before, but never over the asker's market price
    (`Economy.Offer`, `marketCapsPay`); the way's part is unchanged.
  - A place does not ask for what its own stall holds enough of (`Economy.SellsItself`).
  - **The numbers:** it takes the easy coins out of the way to the ship, so the middle crew orders her after 8.7 hours, not
    7.5 (D34's amendment of the same day, `docs/research/evenings-to-the-ship/built.md`), and 43% do in 5 to 9 hours, not 48%. Over 40 seeds of the closed economy the crew's share of the world's coins after a hundred days
    is 12.1%, 12.3% before.
  - **Reopen if:** crews find too little to earn at the city (then the way's part pays more, never the goods).
- **Built by:** this session's study (`docs/design/studies/gameplay-loop-2026-11-23.md`), `Scripts/Goals/`,
  `core/Tests.Goals/GoalsTests.cs`. Not yet wired into the game.
