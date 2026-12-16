# Games: the games played with friends

## As a module (R25)

- **Is:** `Boat.Games` (R17): the games' rules as plain C#. Not the game post or the hands that play (the game's).
- **Faces:** `GameBoard` (what a game's board shows). **May reference:** `Boat.World` (its `.asmdef`, held to `tools/work/modules.txt` by the lint).
- **Shaders:** none. **Tests:** `core/Tests.Games/` (16 files). **Scene part:** none.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`. The rest of this file is its detail and its gotchas.

The rules of the mini games the owner chose (the village set and the fireside games), plain C# built in the core
(`core/World/World.csproj` takes every file here) and tested there (`core/Tests.Games/`). It uses only the `world`
module and `core/UnityMath`; the land uses it (`Land/GamePost`, G2 and G3: the map's `land uses ... games`). Nothing here reads the clock, the scene or another
module: it is told who did what, and the shared clock's time (`GameClock.Now`) each thing was stamped with. Nothing
in the village set is random. Rounds are not saved. The words: `docs/design/GLOSSARY.md` (game post, ribbon, notch, round, count-in,
tag, home free, the shy, tug rope, drum, echo, throw; for the boards, carved tallies, shuffle and cut).

The boards and the tallies (the second half of this file) are the one place chance is allowed (D40): a shuffle
made by a player's hand in full view, from the seed, the shared moment and the cut.

Players are ints, the network's player number (`Shared.Me`). Times are doubles in shared-clock seconds. Every number
is a named setting at the top of its class.

## The village set and the fireside games

### The game post's round (`GameRound`, G1)

- `Strike(player)`: before a round, or after one, ties your ribbon, or unties it if tied (`Struck.Tied`, `Untied`);
  in play it is the game's (`Struck.ToTheGame`: home free, say), and nothing from a player not in.
- `Untie(by, player, apart)`: anyone may untie a ribbon whose owner is more than `UntieFrom` (30 m) off, but not in
  play. `Leave(player, now)`: a player who leaves the session.
- `Hold(player, now)` and `Let(player)`: a closed hand on the post. `Step(now)` each frame returns what is heard:
  `Knock` (count-in 1 and 2), `Started` (the third), `FallingKnock`, `CalledOff`. The count needs every player in
  (`Fewest` two at least) holding throughout; a let-go or a new ribbon stops it and the next hold counts from one.
- In play, everyone in holding again (each hand taken after the start) knocks three falling knocks and calls the
  round off, with no winner. A hand still on from the count-in does not count toward that.
- A game ends the round by `Win(winners, now)` or `CallOff(now)`; each winner is cut a notch (`Notches(player)`,
  the session's tally). Fewer than two still in ends it with no winner.
- State to send, a post at a time: `Players` (ribbon order), who is `Holding`, `Phase`, `Knock`, `FallingKnock`,
  `Winners`, the notches; `Version` moves on each change.

### Race to the bell (`BellRace`, G3)

Made when the race stake's round starts. `Strike(player, stamp)` for each strike on the dock's bell: `Plain` from
someone not racing (the bell's own strike, a raft as now), `Finish` or `Later` from a racer (no raft), `Again` for a
second. Order is by stamp; `Step(now)` waits `SettleFor` (0.5 s) after the first stamp for a nearer one still on its
way, then the round goes to every finish within `TieWithin` (0.15 s) of the first. `Tolls(player)`: three for a
winner, one for a later finisher.

### Hide and seek (`HideAndSeek`, G4)

Made when the round starts. `Step(now)`: a knock after the start (`ChooseWithin`), whoever still holds the post
seeks (two holding, two seek; no one, the round is off; everyone, it ends with no winner); then `CountKnock` 1 to 30,
one a second, and a seeker letting go before the 30th calls it off. Then `Tag(seeker, hider, apart, stamp)` (refused
past `Reach` 1.8 m plus `Slack` 0.5 m, from the host's own copies of the bodies), `HomeFree(hider, stamp)` (a hider's
strike on the post) and `OutOfBounds(hider, stamp)` (`OutOfBounds(onHomeGround, aboard, outToSea)` says when) are
judged by stamp after `SettleFor`, the first stamp winning. It ends when no hider is left hiding: those home free
win, else the last tagged (out of bounds never wins). `Of(hider)` and `TaggedBy(hider)` for the handprints.

### The sandcastle contest (`SandcastleContest`, G6)

Made when the round starts; it lasts `BuildFor` (5 min), `MinuteKnocks(now)` a knock each minute and `EndKnocks`
three at the end. The heaps live in the land module: a castle stamped in a round is stamped with
`SandcastleBook.Stamp(id, yaw, maker, now)` or `Pour(at, height, yaw, maker, now)` (the old calls stamp it as
nobody's, `Heap.Nobody`, so play is as it was). Give the contest each heap as a `Castle` (maker, `stampedAt`, the
foot's height `at.y`, `castle` as standing); `Step(now, castles, stillWater)` judges at the end: the lowest standing
over the still water wins for its maker, within `TieWithin` (1 cm) a tie, only castles a player in stamped during the
round. Feet: `SandcastleBook.Trample(feet, walker, contest.OnlyOwnKnock)` in place of `Inside` and `Knock`.

### Tug of war (`TugOfWar`, G8)

Made when the round starts (the rope held stands in for holding the post; once in play, the rope's hands are the
game's, not the post's). `Take(player, side, now)`, `Let(player, stamp)`, `Stroke(player, stamp)` for each stroke hand
over hand; `Step(now)` each frame. `Middle` is the rag's offset from the middle line (toward `TugSide.Right`
positive): send it about 20 times a second, and drag each body along it. `Ended`: `AtStake` (past `StakeAt`, 2 m),
`LetGo` (a side all letting go within `LetGoTogether`; `Tumbled(side)` is the side that falls back), `Dropped` (a side
let go one by one), `Time` (`LastFor`, 90 s; `Tie` within `DeadOnMiddle` of the line). `Weary(player)` to show tiring.

### Echo for the drums (`DrumEcho`, G15)

Made when the drums' round starts. `Strike(player, tone, stamp)` for every stroke on a drum (tone 0 to 3: the drum
and the middle or the edge), true when it counts; `Step(now)` each frame returns `Phrase` (the leader's phrase is
done), `Passed`, `Out` (play the dull thud from that player's drum), `Won`. `Leader`, `Turn` (an index into `In`) and
`Stage` say whose strokes count; others are ignored. A wrong tone, a gap out by more than `GapAllowed` (15% of the
leader's or 80 ms), or no echo begun within `BeginWithin` (6 s) is out.

### The throw (`Throwing` in World, shared with the ship's harpoon gun, G10) and the coconut shy (`CoconutShy`, G11)

`Throwing.Share(woundFor)` (over `WindUpFor`, 1 s), `Throws(share)` (under `LeastShare` it is the plain drop),
`Velocity(share, mass, look)`; `From`, `Fly` and `Lands` step the flight at a fixed step, the same every time. The
host flies the thrown thing; a joiner sends the share and the look.

`CoconutShy` is made when the round starts: `ToThrow` is the player whose turn it is (ribbon order, a throw each in
turn, `ThrowsEach` three); `Throw(player, stamp)` refuses one out of turn (the plain drop); `Hit(target, thrower)`
when a coconut falls off its cup (`Nobody` for a wave or the wind); `Step(now)` ends it `SettleFor` after the last
throw, most knocked winning, then all stand again.

## What Unity's half must build for the village set, in order (G2, G3, G5, G7, G9, G10, G11, G16)

Built (G2, G3, on the Mac, batch 6): the game post and the race stake in the village (`Land/GamePost`,
`../Land/CLAUDE.md`, "The game post and the race stake"); the race stake is laid, not yet carried (a `LooseKind`).

1. **G2 the game post:** a post from the building kit laid by `Village`, with a crossbar and a knocker; a strike ties
   or unties a ribbon in the player's colour, a closed hand holds; the knocks and falling knocks from new recipes
   in `AskedSounds`, heard 150 m off; a notch cut under each winner's ribbon. The host keeps each post's
   `GameRound`; a joiner's strike and hold are sends refused out of reach; the state goes out a post at a time. A
   round in play holds the world's pace (a new `PassingTime.Why`, Playing), unless the owner says otherwise.
2. **G3 the race:** the race stake as a one-hand `LooseKind` stood like a torch and working as a carried post; in a
   race `DockBell.StruckHere` asks `BellRace.Strike` first, a strike carrying the striker's `GameClock.Now`; a racer's
   strike brings no raft; three tolls for a winner, one each after.
3. **G5 hide and seek in the world:** the tag (an empty hand closed looking at another player within reach, the aim
   ring on their body, a send); the seeker's dark view while holding through the count; the handprint on a tagged
   back; the host judges tags and bounds.
4. **G7 the contest in the world:** a post by the moulds' shelf; the knocks; `Sandcastles` stamps with the maker and
   the time during a round, `HeapShared` carries `maker` and `stampedAt`, its knock-down calls `Trample`; the host
   judges and a pennant in the winner's colour is stuck in the winning castle.
5. **G16 the drums:** two drums and a seat at each; four tones made from numbers; strokes stamped and sent, played by
   others at the stamp plus 150 ms; Echo on a post.
6. **G9 tug of war in the world:** the rope, the middle log and the stakes on the village's beach; taken anywhere
   along it and hauled hand over hand; bodies dragged along it; the losers stumble and sit; strokes are stamped
   sends.
7. **G10 the throw in the world, then G11 the shy:** the aim ring fills while the other hand winds up; opening the
   holding hand throws; the host flies it; a joiner's throw is a send refused unless it holds the thing. Then the
   shy, the coconuts (`LooseKind`), the basket and the throw log; a hit recorded by the thrower's id.

Checks: `dotnet test core --filter "FullyQualifiedName~GameRoundTests|FullyQualifiedName~BellRaceTests|FullyQualifiedName~HideAndSeekTests|FullyQualifiedName~SandcastleContestTests|FullyQualifiedName~TugTests|FullyQualifiedName~EchoTests|FullyQualifiedName~ThrowTests|FullyQualifiedName~CoconutShyTests"`.

## The boards' and the tallies' rules (G12's core, G13, G17, G19, G21; D40)

Proved by `dotnet test core` (`core/Tests.Games/GameBoardTests.cs`, `CongkakTests`, `MuTorereTests`, `KonaneTests`,
`MorrisTests`, `CardsTests`, `CasinoTests`, `GoofspielTests`). They use only `Seeded` (the world module) and nothing
of the village set's files in this folder.

### One interface: `IGameBoard`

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

### The tallies (D40)

`Cards`: 52 tallies, a tally the number `suit * 13 + rank - 1`; suits fish, shell, bird, star. `Cards.Shuffled(seed,
sharedSeconds, cut)` is the order: a Fisher-Yates whose draws are `Seeded.Unit(seed, moment, cut, i)`, the moment
the shared clock to the thousandth of a second (`Cards.MomentStepsASecond`). The cut is only an input to the sum
(the deck is not then turned over at the cut). `Deck` deals round from the top. Casino is two to four players
(Royal Casino's values: 1 to 13, so a 13 can build); Goofspiel two or three (one hand suit each, the stars the
prizes).

### What Unity's half must build for the boards (G12 and each game's board task)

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
  check the deal was the shuffle's (the owner's question, under Open). Goofspiel's laid tally stays with the host until
  every player has laid.
- **The end:** `Winners` gives the notches on the board's rail, every tied player one.

### Open

- Whether every machine is sent the moment and cut at the shuffle (each could then work out every hand) or only at
  the round's end (my pick, so the deal can be checked but not read before).
- Whether dice or knucklebones between players follow from D40.

Checks: `dotnet test core --filter "FullyQualifiedName~GameBoardTests|FullyQualifiedName~CongkakTests|FullyQualifiedName~MuTorereTests|FullyQualifiedName~KonaneTests|FullyQualifiedName~MorrisTests|FullyQualifiedName~CardsTests|FullyQualifiedName~CasinoTests|FullyQualifiedName~GoofspielTests"`.
