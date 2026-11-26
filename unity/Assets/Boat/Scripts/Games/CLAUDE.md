# Games: the games played with friends

The rules of the mini games the owner chose (the village set and the fireside games), plain C# built in the core
(`core/World/World.csproj` takes every file here) and tested there (`core/Tests/`). It uses only the `world`
module and `core/UnityMath`; nothing in the game uses it yet. Nothing here reads the clock, the scene or another
module: it is told who did what, and the shared clock's time (`GameClock.Now`) each thing was stamped with. Nothing
is random. Rounds are not saved. The words: `docs/design/GLOSSARY.md` (game post, ribbon, notch, round, count-in,
tag, home free, the shy, tug rope, drum, echo, throw).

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

### The throw (`Throwing`, G10) and the coconut shy (`CoconutShy`, G11)

`Throwing.Share(woundFor)` (over `WindUpFor`, 1 s), `Throws(share)` (under `LeastShare` it is the plain drop),
`Velocity(share, mass, look)`; `From`, `Fly` and `Lands` step the flight at a fixed step, the same every time. The
host flies the thrown thing; a joiner sends the share and the look.

`CoconutShy` is made when the round starts: `ToThrow` is the player whose turn it is (ribbon order, a throw each in
turn, `ThrowsEach` three); `Throw(player, stamp)` refuses one out of turn (the plain drop); `Hit(target, thrower)`
when a coconut falls off its cup (`Nobody` for a wave or the wind); `Step(now)` ends it `SettleFor` after the last
throw, most knocked winning, then all stand again.

## What Unity's half must build, in order (G2, G3, G5, G7, G9, G10, G11, G16)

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
