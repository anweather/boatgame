# The boards' and the tallies' rules (G12's core, G13, G17, G19, G21; D40)

For the curator to fold into this folder's `CLAUDE.md`. Plain C# with no Unity in it: built by
`core/World/World.csproj` (one line a file prefix, `Games/GameBoard*.cs` and so on) and proved by
`dotnet test core` (`core/Tests/GameBoardTests.cs`, `CongkakTests`, `MuTorereTests`, `KonaneTests`, `MorrisTests`,
`CardsTests`, `CasinoTests`, `GoofspielTests`). It uses only `Seeded` (the world module) and nothing of the other
games' files in this folder.

## One interface: `IGameBoard`

Every game is a class that answers the same few questions, so one board component can host any of them:

| Member | What it is |
|---|---|
| `Players`, `Played`, `Over`, `Winners` | how many sit at it, moves made, the end, who won (more than one is a tie) |
| `ToMove(p)` | whether player `p` may move now (Goofspiel: every player who has not laid this turn) |
| `Legal(p, move)`, `Play(p, move)` | a move checked; played, or refused with nothing changed (`false`) |
| `Choices(p, list)` | legal moves to light, and for the simple players of the tests (Casino: the plain ones, not every set) |
| `SeenBy(p)` | the small array to send player `p`; `GameBoard.Everyone` is the host's whole view |

A move is a `BoardMove`: `A` and, for a move from one place to another, `B` (`BoardMove.None` when it is one
place). Stones in an array are `GameBoard.StoneOf(player)` (1 and 2), empty 0.

| Game | Its array (`SeenBy`) | A move |
|---|---|---|
| `Congkak` | 16 cells (pits 0 to 6, store 7, pits 8 to 14, store 15) and whose turn | the pit (`A`) |
| `MuTorere` | 9 points (0 to 7 round the rim, 8 the middle) and whose turn | `A` to `B` |
| `Konane` | size by size cells (row times size plus column), whose turn, the phase | a lift: `A`; a jump: `A` to `B` |
| `Morris` | 24 points, whose turn, the stones in each hand, whether a take is due | a lay or a take: `A`; a move: `A` to `B` |
| `Casino` | a header (whose turn, dealer, deck left, over, players, last to take), each player's hand (count, faces or `Cards.Hidden`), taken count, sweeps, points; the mat's piles (count, value, owner, compound, faces) | `Casino.Trail(slot)`, `Take(slot, piles)`, `Build(slot, value, piles)`: `B` a mask of mat piles |
| `Goofspiel` | turn, prize, rolled on, over; each player's points, laid (`Cards.Hidden` to the others), last shown, hand mask; the prize row | the rank laid (`A`) |

Ties: Congkak an even split of stores; Mū tōrere a position a third time; Kōnane none; morris fifty moves without
a mill (`Morris.MovesWithoutMillForTie`) or a position a third time (`Morris.End` says which end it was); Casino
and Goofspiel even points. Congkak's sowing is given out as `Congkak.Path` (lift, drop, take, again, sweep, each
with its pit) so it can be drawn shell by shell; `Congkak.TurnsAtMost` is a guard the 10,000 games never reach.

## The tallies (D40)

`Cards`: 52 tallies, a tally the number `suit * 13 + rank - 1`; suits fish, shell, bird, star. `Cards.Shuffled(seed,
sharedSeconds, cut)` is the order: a Fisher-Yates whose draws are `Seeded.Unit(seed, moment, cut, i)`, the moment
the shared clock to the thousandth of a second (`Cards.MomentStepsASecond`). The cut is only an input to the sum
(the deck is not then turned over at the cut). `Deck` deals round from the top. Casino is two to four players
(Royal Casino's values: 1 to 13, so a 13 can build); Goofspiel two or three (one hand suit each, the stars the
prizes).

## What Unity's half must build (G12 and each game's board task)

- **The board:** a resting place of a new kind with two spots facing each other (more round Casino's mat), the
  look picking a pit or a point (the aim ring on it), a hand closing to take a stone and opening to lay it. One
  component holds an `IGameBoard` and draws it from `SeenBy` of the player on this machine; the stones are drawn
  from the array, not loose things.
- **The host keeps the board.** A seated player's move goes to the host as a send of `A` and `B`; the host calls
  `Play` and, refused, sends nothing new (the stone goes back with a dull knock); played, it sends each seated
  player `SeenBy(that player)` and the onlookers `SeenBy` of a player not seated (for Casino that shows every hand
  face down). For Congkak it sends the path too.
- **The tallies held and laid:** your hand fanned in front of you, faces to you only (drawn from your own
  `SeenBy`); the others' hands as backs. The shuffle is the shuffler's hands at the board: the host takes the
  moment the hands let go and the cut the hand gave, and deals by `Cards.Shuffled`.
- **What is sent to whom:** the host alone keeps the moment and the cut until the round is over, and tells each
  player only their own faces; at the round's end it sends the moment and the cut to all, so any machine can
  check the deal was the shuffle's (the owner's question, below). Goofspiel's laid tally stays with the host until
  every player has laid.
- **The end:** `Winners` gives the notches on the board's rail, every tied player one.

## Open

- Whether every machine is sent the moment and cut at the shuffle (each could then work out every hand) or only at
  the round's end (my pick, so the deal can be checked but not read before).
- Whether dice or knucklebones between players follow from D40.
