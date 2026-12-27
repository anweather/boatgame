# Before the friends: do two friends see one world? (2026-12-24, brief 395)

Looked at: `batch/pc-2026-12-24` (b72676c01) against 0.0.13, by the code and in plain C#; Netcode 2.13.3 and Unity's sessions read in their own source. **There was no Unity here:** nothing
below was seen on two screens. What needs that is in "For the PC".

**All 46 parts gone through and some forty suspicions looked at: 16 are faults, 12 mended (nine commits) and 4 described, one of those known before.** #1741 was known and is not counted.
Two faults were seen to happen here (the chart too long, the animals' number); the others were read in the code, and their tests hold the rule that mends them.

## Mended, worst first

| What a friend would have met | How often | Proof |
|---|---|---|
| **They join and are not with you.** Whoever was ashore in their own saved game stood there still, in your world, up to many kilometres off. Aboard a ship you have not launched they stood on nothing one can see | Whenever a friend joins out of a game of their own, ashore elsewhere: likely tonight | `KeepsItselfTests`. Now put beside the host two seconds after joining. Who only lost the line stays where they were |
| Set ashore beside you on land their computer has not raised yet, they would sink to the sea's level and be shut in under the hill (also after the host's Load) | With the one above, and at a Load far away | `KeepsItselfTests`. Held in place until the land stands, a minute at most |
| **You do not hear each other any more.** After the host's game closed and hosted again with a new code, the friend's voice stayed in the old channel | Every time a host starts again and the friend does not | By the source, and the rule in `JoinWaitTests`; needs the PC |
| **Their chart stands still for good.** One call of the network carries 32,000 letters; a crew's chart after two boats sailed 200 km each has 46,071. From then on an error every few seconds, and one who joins later has no chart | After some long evenings, sooner when you sail apart | `ChartTracksTests`, `TextPackedTests`. Sent packed: 14,477 bytes |
| **F6 to F9 of a friend.** Over two kilometres from you they sent the raft to the village, and were then pulled aboard your boat | Whoever presses it when alone on the raft | `SharedRolesTests` |
| **Coins gone, nothing bought** at the second village, when the host had been there once and is far away now. Had the host never been there, the stall was empty and took nothing | A friend trading there alone | `TradeRoundTests` |
| All animals of an island gone for everybody while a friend whose line fell often holds one: the eighth to join since the host began has a number the animals had no room for | Rare: seven joins and leaves in one evening, refused ones too | `AshoreLifeTests`, seen to throw before |
| The goat of a friend who left could be led by nobody again | A friend leaves with the rope in hand | `AshoreLifeTests` |
| Who comes ashore later sees no goat on your rope and no crab in your hand | Each time | `AshoreLifeTests`; told again every four seconds |
| The strange canoe a friend tows home never arrives: in the host's world it lay where the host last saw it | One of six things that lie half way | `KnownShoresTests` |
| A friend on this version joining a host who still has 0.0.13 read every part's name, 464 letters, in the refusal | Today, until both have it | `NetVersionTests` |

That is eleven rows and twelve faults: the first row holds two.

## Not mended, and what to say

(All four are mended since: `whoever-is-there.md`.)

| What one sees | How often | What to say |
|---|---|---|
| **The big moments wait for the host.** A singer of the old song sits and sings on a far city's quay but does not answer a friend who is there alone; the finished ship is not launched; the village's people do not go ashore from the ship. The machine that decides looks only at a city or shore that stands on that machine | A friend alone at a far city, the host kilometres away | "Take the host along to the cities." |
| Only the host can pay for the ship (known, in the notes) | Always in a session | "Give the host your coins: open your palm." |
| The host's own F6 to F9 do nothing while a friend's computer runs the raft, over two kilometres off | Rare | "Come nearer first." |
| Who joins again wears another colour and another face: both go by the number of the joining | Every time somebody joins again | "It is still me." |

Mending the first means deciding by the friend's machine, or by the plan alone as the second village's stall does now: a day's work, not an afternoon's.

## The parts: what must the second computer know, and is it told?

"The clock" means worked out on each machine from the seed and the host's clock and weather, so nothing is sent. "Same switch": a friend without it is refused and told why.

| Part | What is shared | How | If it is not |
|---|---|---|---|
| slow-sun, storms-at-home | the sun's pace, which fronts bring a storm | the host's pace, followed | another hour, another storm |
| first-day-waits | how far the sun lags, and the hour's shift it is laid into | the host works it out and sends both; same switch | another hour |
| sit-together | who sits, what their boat meets | each player's own word; the host sets the clock | time would run for one |
| cay-made, home-village-made, near-isle, new-home, broken-cliffs, evening-door-rock, worn-gorges, home-planted, island-plants, island-homes | where things stand | seed; same switch | two shores |
| made-islands | on or off, and the seed | sent; a joiner switches | two worlds |
| people, village-weather, hand-first | where each person is | the clock | small steps aside differ, on purpose |
| talk | who says what to whom | sent, open talks again every 3 s | silence |
| trade, raft-made | board, purses, chests, the raft's steps | the host's text, on change and every 8 s; a hand asks the host | two purses |
| ship-made, ship-on-the-slip | her story and pieces | with the boat; with the asks | a ship and a slip at once |
| pulled-up, left-safe | whether she lies up, where | with the boat | she slides for one |
| wind-shadow | nothing | the clock | |
| animals-ashore | what a hand took | sent, now again every 4 s | the goat above |
| whales | which boat she turns to, a strike | sent every 5 s | she passes elsewhere |
| dinosaurs | the hunt | the lowest number among those ashore tells | two hunts |
| legends, far-sights, trails-to-views | nothing | the clock, the seed | |
| song-in-pieces | the crew's story, the song at the fire and since when | text, on change and every 3 s | one who joins mid-song comes in at the right line |
| everybody-aboard, new-home's deeds | who is where, what was brought | text, on change and every 3 s | |
| storm-over-home | when, and what it left | the pace; text every 5 s; the same to the letter, so the village is not built again | |
| somebody-knows | shores told, the six things | text, on change and every 10 s | the canoe above |
| no-arrow-at-sea | the crew's one chart | text, every 2 s when changed and every 10 s | the chart above |
| town-hands, deck-voice, town-nights | doors | sent | (towns are off) |
| keeps-itself | nothing: a friend's world is never kept over one's own save | | an evening lost; it is not |
| beach, trodden-ground, many-stars, ears, song, hand-shown, helm-shown | nothing: picture, sound, own hand | | |

## The evenings that were tried on paper and hold

- **Joining** at night, in a storm, while the host sleeps or the song is sung: clock, weather, storm, ruin and song come within ten seconds. A night being slept through stops until the friend lies down too.
- **The host leaves and comes back:** the friend plays on alone, their own save untouched; joining again takes the host's world.
- **A line that stands still for ten seconds:** the friend's clock waits, then catches up in one step; the session holds for sixty.
- **Both take one thing at once:** the host gives it to one; an offer bought, a token or a heap of coins goes once.
- **Low and high detail:** detail is asked only by what draws. No wave a boat feels, no wall and no place hangs on it.
- **Another version or switch** is refused, and both are told.
- **The islands' files** are read only with the very build that made them, else made anew by the same sums: two Windows machines agree. A Mac was not tried; this version is for Windows alone.
- **Whose:** chart, asks, board, chests and the ship are the crew's, in the host's save; each has a purse of their own there and finds it again (online too, by the player's lasting number).

## For the PC (three minutes each, the first two before it goes out)

1. **Joining from one's own game.** Two copies with save folders of their own; the second goes ashore at the second village, saves, starts again and joins the first, who stands in the home village. Look: within
   some seconds the friend stands beside the host, on the ground. Log: `CREW ... put beside the host`, perhaps `NET PUT BACK held ... s`.
2. **Voices after a host's end.** `Host`, join by the code, close the host's game, start and host again, join with the new code without starting the friend's game again. Look: both hear each other; the log's
   `NET VOICE on, channel` is the same on both. Also: pull the friend's network for two minutes and join with the same code.
3. **The second village's stall.** The host in the home village, the friend by boat at the second village: flax lies there with its price, a hand on the coins buys it, a coconut laid on the mat is answered with coins. The host's log: `the near stall is kept for a friend`.
4. The two-player runs `local`, `ashore`, `chart`, `handback`, `leave`, `skips` and `online` again: joining, the chart's message and the skips were touched.
