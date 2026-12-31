# No stops while one walks (brief 627)

The picture hung for 0.1 to 0.35 s again and again in the valley and the castle town. **No Unity was here: nobody has walked this, and no picture was timed.** Every number is the game's own plain code run under .NET on this machine; the game's Mono takes two to nine times as long.

## In short

- **Why so long:** to plan one fog bank the game read three game days of weather, half a minute at a time; a calm, two.
- **Why again and again:** plans were made for the place and moment asked, at the moment they were needed, by whoever asked first. A game day is 20 minutes, so plans run out all the time, and each new place asked needs its own: the cloud on two far peaks, the sea's memory, the animals (of every island near, two and a half minutes ahead), the low star. The sky had its own plans made ahead by a worker, but not these.
- **What had not changed and was worked out each time:** three plans in four were for fogs that were over or could not yet have begun. The rain's memory and the animals planned fog and calms and then read only the rain.
- **Now** nothing asked by the thread that draws plans anything. Every asking has a worker make what will be wanted within two minutes and 600 metres. Same fog, same calms, to the bit.

| Thirty minutes' walk, .NET | The longest hold of a plan, after the start | Plans made by the drawing thread | Now |
|---|---|---|---|
| the valley | 12 ms, the animals | 7 fogs | none; no asking over 5 ms |
| the castle town | 19 ms, the animals | 5 fogs, 1 calm | none; no asking over 5 ms |
| the valley, the day moved on by three hours | 14 ms, the animals; 13, the sea | 10 fogs, 1 calm | none; no asking over 5 ms |
| **the first moment at a new place**, as after every jump of a scripted walk | **1,850 to 1,990 ms, then 155 to 370** (up to a second of the first is home's own making) | 76 to 80 fogs, 2 to 6 calms | none; 27 to 42 ms once |

By the Mono factor the walk's holds are 25 to 170 ms, which fits the PC's hangs. The largest it saw may have been its jumps.

## The others of the kind, dearest first

What had taken over 20 ms by name in any log or write-up here, and what is made anew by the hour, the weather or a new square. Most logs are the Mac's of 26 December with three games on one machine, so their numbers are high; "times" is how often over 20 ms.

| What | Longest seen | Times | What it is | Now |
|---|---|---|---|---|
| **`CrewChart.Feed`**, and part of **`Islands.Update`** and `Sea.Bend` | 321 ms at a great city | 2 | each island measured at 1,024 points the first time anybody asks what is near: at every new square of the sea, and after a jump | **mended:** workers measure them all once the world is laid. .NET: a new square 27 ms, now 4; a jump 122, now 2 |
| **`HurryBoat.Signs`** (inside `Hurrying.Update`, 27) | .NET 87, mean 12 | each 10 s of a hurried passage | half an hour of storm, fog and calm looked through, with their plans | **mended:** on a worker, the last answer stands |
| **`BeastsDrawn.Ask`** | 170 | 1 | the animals' own rule takes 0.1 ms. What is left is every animal's voice asked for from the disk in one picture, once a game day. That this is the 170 is read from the code, not seen | **mended:** one voice a picture |
| **`VillagePeople.Where`** | 137 | 7 | where everybody is: 0.03 ms for 24 people, 0.4 for the castle's 997, but the first asking after a village is laid 16 | **mended:** the worker that lays the village asks first |
| **`ShoreSignsShown.LateUpdate`** | 57 | 6 | the same 1,024 points, again, for the sign over each far shore | **mended:** a worker; the sign comes a few pictures later |
| The cloth on a table hill (`-sleeping-hill`) | not in a log | each quarter hour | three hours of wind, with fogs and calms | mended the same way |
| `Sea.Remember` | 122 | 2 | the fogs' and calms' plans, waited for | gone with them |
| `VillagePeople.Update` | 432 | 19 | besides the above, Unity's own part as a village's new day is laid: its crowd, talk, animals | left; needs Unity |
| `PauseMenu.Update` | 146 | 2 | the save written down as the menu opens | left: nobody walks then |
| `TradeInPlay.Update` | 97 | 15 | the stall and board raised, once | left |
| `NetBoat.Update` | 83 | 16 | friends' boats; only seen with three games on one machine | left |
| `PlantsStep.Draw`, `UnderfootStep.Draw` | 80, 73 | 7 | plants and stones laid round one, by the square | left; Unity's meshes |
| `BankReader.Update` | 77 | 6 | sounds handed over | left |
| `Sea.StormsAhead` | 77 | 3 | already on a worker; what holds is not known | left |
| `RaftFires`, `Wake`, `LivingSound`, `Reef`, `CitiesInWorld`, `SeaByEarSound`, `BoatStandIns`, `HullsAhead`, `HandsAndPurses` | 73 to 47 | 1 to 13 | one-time work, or three games on one machine | left |
| `PassingTime.StormSigns` | .NET 1.1 | each 10 s of the world while all rest | storms alone, no plan | left; first if resting stutters |
| Brought by hand: a storm, calm or fog "in ten minutes" | seconds | once | two days searched through | left: somebody asked for it |

## Proved

- **The test asked for** (`core/Tests.Sky/NoStopsTests`): fifty minutes in the valley, the castle town and under sail, two players, one on a quick machine and one whose workers take four seconds. The longest slice of a plan on the drawing thread, counted in looks at the weather, is **0**; no plan was missing once under way; and all 10,000 readings of each way equal, to the bit, what is worked out on the spot. It caught a real gap: under sail a fog came into reach from outside the squares looked at.
- `core/Tests.Landplan/OutlinesAheadTests`: sailing and jumping, the drawing thread measures no island, and each is the same island.
- Unity's compile without Unity, all 88 assemblies, and the lint: right. The tools' new test: green.
- **Every core test project was run**, with the long fog, calm and weather tests. Eight tests are red. Seven are in the joined islands: four of two cities' ground, told in the second play build's report with the same numbers, and three about kept rock and stones, which I ran on `stack/play-full-speed-4` itself: red there with the same values. The eighth says `tools/kit-bench/Meshes/Program.cs` names a village by hand, a file not touched here.
- After those runs I changed only `ShoreSignsShown`, which the core does not compile; Unity's compile and the lint came after it.
- The fourth play build was merged once more after that (falling water, river mouths, the cheaper sea). On the joined state only this went again: Unity's compile, the lint, and 51 tests of the fog, the calms, the weather then and the islands made ahead; all green.
- What was mended in the hurried passage, the cloth, the voices, the village's first asking and the shore's sign is compiled, not run.

## What is not right

1. **Nobody has seen it.** If a hang is left, the command below names it.
2. **After a leap** (a jump, a load, the hour moved on) the plans are new. The jumps of the game wait for theirs first, as before, and now for the calms too. Any other leaves up to a second or so in which the sky keeps the wind and fog it had; the sea leaves the calm out and works its memory out again once it is there. Two players may differ for that second, never after.
3. **While all sleep** the world runs up to 60 times as fast and two minutes ahead are two seconds. The workers should have it; not tried.
4. **Found, not touched:** the sea remembers the weather by the unmoved hour. Once a crew has slept or moved the hour, its memory has other afternoon storms and calms than the sky had, and every plan is made twice. To put it right changes the sea in saves, so it is the curator's to say.
5. In the first seconds after the dark, before the workers are through (some 550 islands), a jump to a far place still measures its islands itself.

## For the PC

```
node tools/measure/play/stops.mjs out/stops --before <the second play build's Boat.exe> --after <the new Boat.exe>
```

It walks the meadow and the castle's street, some four minutes each, in the world's own weather, and prints every picture over 25 ms with its place, its second and what it was doing, then a line a place: `STOPS valley: 3 in 241 s, the longest 61 ms`. About 12 minutes a build; one build alone without `--before`.

- **The old build must say the second:** build it with this branch's `unity/Assets/Boat/Scripts/Measure/FrameWatch.cs` put in, or read its `try.log` by eye; the tool says so.
- The walk was never tried on the ground. `STUCK` lines do no harm. If a place says `NOT walked`, look in `try.isle.said.txt`.
- Right: no `Fog.Plan` or `Calm.Plan` anywhere. By eye: a fog still comes by haze and wall, and the cloud on home's peak is there.

Without Unity: `dotnet run --project core/Experiments/NoStops -c Release -- valley 30 0 before` (and `now`), `dotnet run --project core/Islands -c Release -- stops`.

## What comes next

1. The command, on both builds.
2. `VillagePeople.Update` as a village's day turns, with Unity at hand: put markers inside it first.
3. The sea's hour, if the curator says yes.
