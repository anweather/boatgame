# D23. Chance is rare, and seen when it happens (2026-11-23)

**Status:** Accepted (the user, 2026-11-23: "some level of chance, but not like a dice roll chance ... pretty
visible and not super common so minimal chance and when there is a chance, it should be obvious that something is
happening that's chance based"). Amends D2. Amended by D40 (2026-11-25): a game the players choose to play among themselves may be shuffled and
dealt by a player's hand in full view; it is not a chance moment, is not counted in the one in ten minutes, and changes
nothing in the world.

- **Decision:** a few things in the game are left to chance, and each is a **chance moment**: something the player
  can see is undecided while it is undecided, and then sees settle.
  - **Seen.** A chance moment always starts with a sign that something may happen, lasts long enough to see (5 s
    at the least), and ends with what happened, shown. Nothing is rolled out of sight; no outcome arrives without
    its warning.
  - **Rare.** About one chance moment in ten minutes of play, at most one waiting at a time. Most of the game stays
    as D2 has it: fixed by the seed, only hidden.
  - **Readable odds.** How likely it is shows in the world and grows with what makes it likelier: the brighter the
    glow, the more likely the strike. A player who watches can judge it and act (take the sail down, get off the
    mast).
  - **Never the whole loss.** Chance can make a situation (a mast split, a line parted, water aboard), never end a
    voyage outright. What the crew does next decides how it ends.
  - **Never a hand's skill.** A stroke, a throw, a grab, a hit lands or misses by what the hand did (D24), never by
    a roll.
  - **The same for everyone.** The draw is a hash of the world's seed, the moment's place and the shared clock (the
    game's one seeded hash, `Seeded`), so every player sees the same outcome and a reload doesn't draw again.
- **On the boat,** all four chosen by the user (2026-11-23); the world's own chance moments are the world's session's:

  | Chance moment | Its sign while undecided | The odds | What can happen |
  |---|---|---|---|
  | Lightning on the mast (in play since B511) | St Elmo's fire: a blue glow crawls up the mastheads and the rigging hums, in a storm cell with lightning | About 1 in 6 a minute of glow for the tallest mast; more the higher and the stormier | The mast splits and its sail comes down; burns; a crew member aloft is thrown down |
  | A chafed line parts (in play since B512: the sheets) | A line that rubs shows fraying strands, then a strand springs loose | Only while it's loaded hard: about 1 in 4 a minute once frayed | The sheet or halyard parts and the sail flogs, to be caught and knotted |
  | A big sea from nowhere | A deep trough opens ahead, the horizon disappears behind a wall of water, seen coming a minute ahead; its crest as white as the odds that it breaks (the user, B490: the wave comes every time, the chance is only its crest) | About once an hour of great storm | Settled in its last 15 s: its crest breaks over the boat (as a breaking crest does, `docs/design/studies/boat-in-water-and-weather.md` 1, at three times the reach), or it rolls under her and its white dies away |
  | Something on the line | A trailed fishing line twitches and its float bobs | About 1 in 3 a twitch | A fish (food), or the bait taken |

- **Why:** the user wants a little surprise in a world that otherwise always answers the same, without the feel of
  a dice roll. A surprise you watch arrive and could have hedged against is tension; one that arrives unseen is
  unfair. Keeping it rare keeps the rest of the world learnable (D2's reason still holds).
- **Reopen if:** players can't tell a chance moment from a fixed danger (then the signs need to differ more), or
  they feel cheated by one (then the odds aren't readable enough), or it becomes common enough that knowing the
  world stops paying.
