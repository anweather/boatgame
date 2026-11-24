# D25. Goals are asks made of deeds, and coins pay for them (2026-11-23)

**Status:** Accepted by the user, 2026-11-23. The money is **metal coins** in bronze, silver and gold, ten of each to the next (the user, 2026-11-23), not cowrie shells; every sum is counted in bronze (`Coins`). First proposed (the user, 2026-11-23: "Define a set of gameplay primitives and then build goals from these.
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
- **Built by:** this session's study (`docs/design/studies/gameplay-loop-2026-11-23.md`), `Scripts/Goals/`,
  `core/Tests/GoalsTests.cs`. Not yet wired into the game.
