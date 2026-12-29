# Two friends in the three cities: who decides, and what is kept

For the PC builder and the curator, 2026-12-24 (brief 437). Read from the code and played by plain machines with a slow wire between them. **No two copies of the game have been in a city yet**: part 3 is the ten minutes that answer it.

"The host" is the one who keeps the world. "Follows" means: from the seed, or the clock friends share, so nothing is sent.

## 1. The table

| Thing | Who decides | A friend beside sees | Who joins in the middle | Who comes back tomorrow | After the host closes and opens |
|---|---|---|---|---|---|
| The three baskets of the way up | The host; a friend says which basket and how many hands, once a second and at each change | One basket, both in it, both hands on its brake | Hears within 2 s, 0.1 s while one moves | It goes on, or fetches whoever waits at an end | The baskets begin at their feet. **Mended:** who was in one stands on the nearest landing (before: in the air) |
| The basket one arrives in (no way up) | Each machine, for its own player, once, 74 s | **No basket** under a friend who is still rising | Nothing to hear | It stands at its head | **Mended:** who was rising stands at its head |
| The rope between two | The host; hands are asked | The same rope, fall and thread | Hears within 0.4 s (3 s if nobody is near) | The gutter hangs for three days, then she is there again | **Kept, 29 December:** the gutter's three days, and each thread under its player's lasting number. A rope in the hands is not. **Mended:** who was out on the beam stands on the boards |
| The two wings | The host | On the rack, on a back, in the air, where it fell | Hears within 5 s | A lost one hangs there again on the second morning after | Kept where it lies; carried or in the air it is on the rack, its flyer where they leapt from |
| The bell under the sea and its cord | **Mended:** the host; a friend's pull is asked. Before, each had a bell of their own | One bell, both in it | Hears within 2 s, 0.25 s while it moves; who sits in it goes with it | It hangs where it was left | It hangs at the town. **Mended:** who was in it is in it there |
| The bell's capstan | There is none in the game: those on deck are not drawn | | | | |
| The chair in the Light | The host; a hand's closing and opening is asked | One chair, the arm, who carries | Hears within 0.5 s near the Light, else 3 s | The old one is at the quay in the dark | **Kept, 29 December:** the day as it stood, the chair set down where it last stood clear |
| The third note | The host says who is answered; how high each hums is sent 12 times a second; the sound follows the shared clock | The same three, the same chord | Hears within 0.5 s near, else 3 s | As they were the day before | Not kept, it is a new day's thing |
| The blue kites | The reel is a loose thing (host); where it flies follows | The same way it points; its swinging settles within seconds | Sees it at once | Tomorrow's wind | The reel is kept |
| Doors of a town | The host, by the great cities' own messages | The same leaf open | Told again every 5 s | The hour sets them | Not kept, the hour sets them |
| Small goods on a town's stalls, bells one strikes there | **Mended, 29 December:** every machine works the same out of the same deeds with their stamps (`TownDeeds`); of two hands on one loaf the first has it | The loaf in the friend's hand, then where it was laid; the bell from where it hangs | Asks the host once and is told all of it | Back in its place in the morning | Not kept: a table is laid again |
| Things carried, laid down, given | The host (the loose things) | The thing in the hand, then gone from its place | Hears all of them | What the book says hangs there | Kept, and the book too |
| Who has heard of which city, what was brought, why one goes back | The host's one book, told whole at a change and every 10 s | The same marks; each hears their own line | Within 10 s | Counted from half a day away | Kept |
| The fire on the Lip, the lamp at the gate, the light under the sea | Follows the book, the hour and the wind | The same | With the book | The same | Kept with the book |
| The lamps | Follow the hour; the nearest get a real light on each machine | The same lit | At once | The same | The same |
| The black river and its waves | Follow the seed and the shared clock | The same water | At once | The same | The same |
| A push off the cave's roof, the mast lowered there | **Only whoever's machine runs the raft** (the host, when both are aboard) | The raft moves for both | | | The raft is kept |
| The people of the two towns, walkers | Follow the hour and the shared clock. **Mended:** they went by each game's own time since it began. One held up by a body falls behind on that machine alone | The same people in the same places | At once | The same | The same |
| The people and fish under the sea, the lamps round the bell | The same, **mended** the same way. Who turns to greet does so for each player | The same | At once | The same | The same |
| What people say | The host; each reads what is said to them | The one spoken to turns | Told again while it lasts | Not said twice | Kept |

## 2. When the line breaks

- **On the host:** whoever is gone is noticed at once or within half a second. The wing hangs on the rack, the rope lies or she takes it again, the chair is put down where it last stood clear, a carried thing drops where it was, the basket with nobody in it goes to whoever waits.
- **On the friend's own machine** (they go on alone): **mended.** Alone one is player 0, which had been the host's number. So the friend had the host's wing on their back and could never take another, stood out on the beam if the host did, or held the host's chair.
- **The host opens a save while a friend flies:** **mended.** The friend was put back where they were saved, and the flight took them away again in the next frame.

## 3. Ten minutes on the PC, two copies

Build with `--mountain`, lay the files with `node tools/make/three-cities.mjs`. In that folder, twice, each with a save folder of its own; the second a minute after the first. `<city>` is the line that `node tools/make/three-cities.mjs flags` prints.

```
Boat.exe <city> -host-local -save-folder "%cd%\save two host" -logFile "%cd%\two-host.log"
Boat.exe <city> -join-address 127.0.0.1 -save-folder "%cd%\save two friend" -logFile "%cd%\two-friend.log"
```

| Minutes | Do | Must be seen |
|---|---|---|
| 0 to 3, `-city-under-the-sea` | Both in the bell. The friend holds the jump, head at the top. Then both hold it at once | Both go up in one bell, neither through its roof, no shaking. Both at once is one pull |
| | Swim to the market and stop before the same person and the same shoal | They are in the same place on both screens |
| 3 to 7, `-city-above-the-clouds -the-way-up` | Both in the first basket, one hand each on the brake. Halfway the host saves, both quit, open again and load | One basket; after the load both stand on the lower landing or the quay |
| | Debug, *The rope*: the host holds, the friend goes out. End the friend's game with the Task Manager | The rope is hers again within a second; nobody hangs there |
| 7 to 9, the same | Both take a wing; the friend leaps; the host leaves by the menu while the friend flies | The friend flies on alone and has one wing, their own; the other hangs on the rack |
| 9 to 10 | A copy of 0.0.14 as released joins (`-join-address 127.0.0.1`) | It reads that the two versions differ; no error in either log |

In both logs, `Exception`, `would not be heard` and `would not read` must not be there.

## 4. Found and left, worst first

1. **Mended, not tried in Unity:** small goods and struck bells are the same for all (`City/Game/TownHandsShared.cs`). Left of it: what is owed at a stall is each machine's memory, so a friend who comes late is not asked for a debt made before; and while the host is far from the town, what a friend held who has gone stays off its table until the host is there or the morning comes.
2. **Mended, not tried in Unity:** the rope's three days, the threads and the chair's day are in the save, in the text of what was brought to the towns (`CityBookText`, version 2 only when there is one of them). It keeps what the rules already say: the gutter three days, the thread for good, the chair its day.
3. **In the city above the clouds nobody answers, and no gift is taken, while the host has not been there yet** (`City/Game/TownInWorld.cs`, `Lay`; `FarTowns/BroughtInPlay.cs`, `Update`): who speaks is decided by the people standing on the host's machine, and they stand there only once the mountain is raised round the host. See it: `-town peak-hanging` without `-town-start` on both, the friend alone by Debug, *Go to the peak hanging*, a hand raised. The baskets, the wings and (**mended**, not tried in Unity) the rope do work then, and in the cave and under the sea all of it does: those two are laid on every machine wherever one is.
4. A friend who has the switches but not the cities' files is let in and has no town under them (`TOWN no file` in their log). Both must play from a copy of the same folder.
5. In the cave only the machine that runs the raft can push off the roof or lower the mast (`WaysInWorld.OnTheRaft`).
6. No basket is drawn under a friend who rises while one stands at the lift's head (`City/Game/TownLift.cs`).

## 5. The version

This branch calls itself 0.0.14 as the release does, but its messages are others. The network now has a number of its own beside the version (`NetNumber.Speaks`, 15 then, 17 on 29 December): a friend with 0.0.13 or 0.0.14 reads "Your friend plays Boat 0.0.14, network 15; you have 0.0.14." A test keeps a sum of everything the network says and fails until whoever changes a message raises the number. Netcode's own `ProtocolVersion` stays 0 on purpose: raised, it would shut a friend out before any word is said.

`-town-start` must now be the same for both, since it holds the evening and the cloud under the town: a friend without it stood under another sky.

## 6. What was proved, and what was not

- **Proved with no Unity:** all 68 assemblies compile for the Editor, Windows and the Mac. The suites of the world, the games, the save's words and the network pass whole, and so do the classes that touch the cities. Two bells, and two streets under the sea, are run side by side at other frame rates and other moments of joining. In Landplan 576 of 578 pass.
- **Red before this branch, and still:** `DoorFallTests.TheWallBesideItIsTheRingsRock`, `FallingWaterTests.TheRockIsWetWhereTheWaterFalls`, and 13 lines of the lint; the same on b3d4f0945 untouched.
- **Only compiled, held by no test:** a flight ended when the host opens a save, the rope begun by a host who is not there, the bell's telling (`DeepBellShared`; its rule is tested), and that the save asks `FairPlace`.
