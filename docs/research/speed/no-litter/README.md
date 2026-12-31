# No litter in the middle of a frame (brief 594)

What the game throws away while it is played has to be swept up, and a sweep stops the picture. **No Unity was here and no frame was timed.** The numbers are bytes counted while the game's own plain code ran under .NET, a minute a place; Unity's own share, the sweeps and the longest frame are for the PC to say.

## In short

| Thrown away a second, plain code | Before | Now | Asked |
|---|---|---|---|
| home by day | about 300 KB | **42 KB** | under 100 |
| the castle town by day | about 4,280 KB | **56 KB** | under 100 |
| a great city, its main street at noon | not counted | **4 KB** | under 100 |
| the open sea | not counted | **4 KB** | under 100 |

![Home, before and now](home-before-and-after.png)
![The castle town, before and now](castle-before-and-after.png)

"Before" is the old code beside the new in the same count. The castle's is at a market corner with 571 of its 997 people within 175 m.

## What is right

- **The castle town's squares** are looked at only once the eye has gone as far as the nearest line where one of them could change, and not at all from afar once all hang (`CastleAtRest`). Tested: the same squares at the same fineness as looking every frame, along whole walks.
- **Where people are and what they do** (`VillageLife`): what was worked out is kept and lent, not made again. A whole day of the castle's people is the same as before to a fingerprint (`7c0ebd0c2d50d63d`).
- **At home:** the singers, who is drawn as what, the talk shown and decided, hands and purses, the animals, the sounds, the weather's pieces.
- **A thrown thing at rest** asks the sea four times a second: 280 times in 70 s where it was 4,200. So does the pool under home's waterfall, which asked for its flow every frame.
- **The check** (`node tools/work/health.mjs --slow litter`): walks from every Update, LateUpdate, FixedUpdate and render pass through all they call, and lists what makes something new, how often times how much. It counts **1,513**, held in `tools/work/health-slow.txt`: more than that fails. The game before this work counts 1,646 by the same check.

Proved: all 87 assemblies compile, the lint ends "no errors", and the tests pass of the people, castle (lived in and in the world), goals, sound, asks, player and what lies between two, with those of the village's talk, night, singers and storms. The whole core set was not run.

## What is not

1. **Nothing was seen or timed in Unity.** A mesh handed to the card, a name asked of Unity or a component looked for also makes litter, and .NET cannot count it.
2. **The check is a rule of thumb.** It cannot tell for sure what is made once from what is made always, so most of the 1,513 are things made once or seldom. The largest groups left: signs of far shores (`HeardShown`), burnt ground (`ScarsInPlay`, cliffs' tiles read), trails raised (`TrailsInWorld`), icebergs and their calvings, islands raised, fires on a raft. None of them runs in the four places' count. Read a finding before mending it.
3. **Two answers may be up to a quarter of a second old:** the sea under a thing at rest, and how much water home's fall carries. A thing that moves asks every frame as before.
4. **The trade's gull** still draws itself anew every frame while in sight.
5. **Already so before this work:** the slow check says 24 classes do several jobs where 23 are held, and ten modules have more unused things than held; one path in `stands-sooner/README.md` is not there; the experiment `EveryFrame` does not build.

## Beside the others

- **582 (`perf/four-slow-places`)** meets this branch in two spots, both small: `core/World/World.csproj` (keep both lines) and `CastleTownInWorld.cs` (keep `Late` from here, `IsHung` from there).
- **586 (`stack/faster-islands`)**: nothing of this branch's making stands in its way.

## For the PC

One line, both builds side by side:

```
node tools/measure/litter.mjs out/litter --before <old Boat.exe> --after <new Boat.exe>
```

It stands forty seconds in each place and ends with `LITTER before > after: home 300 > 42 KB/s, … sweeps/min, … ms | city … | castle … | sea …`: litter a second, sweeps a minute, the longest frame.

- **The old build must know how to count.** Build it from `227b6a6ae` with two files of this branch put in:
  `git checkout perf/no-litter -- unity/Assets/Boat/Scripts/Measure/LitterTold.cs unity/Assets/Boat/Scripts/Measure/LitterTold.cs.meta unity/Assets/Boat/Scripts/Measure/PlaySaid.cs`. Without `--before` it says the new build's alone.
- If it says a place was not counted, read `try.isle.said.txt` in the run's folder. If the castle town "does NOT stand near", take its place from the log's line `CASTLE world 1: the castle town at …` and write it in `tools/measure/land/tries/litter.isle.txt`.
- By eye: the castle's squares while walking and while flying in and out (does any stay coarse near, or missing); a thrown thing on the beach as a wave reaches it.
- Without Unity: `dotnet run --project core/Islands -c Release -- litter home castle`.

## What comes next

1. The line above, from the PC. If a place still sweeps often, `-bench-profile` in a development build names what is left (`tools/CLAUDE.md`, "Garbage a frame").
2. The two merges, 582 first.
3. The check's list from the top, group by group, looking first whether it is made once.
