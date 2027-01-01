# The stops that are left, and one weather for sky and sea (brief 638)

**No Unity was here: nobody has walked this, and no picture was timed.** Every number is the game's own plain code under .NET on this machine; the game's Mono takes two to nine times as long. What only Unity can tell has a mark, and the PC's command names it.

## In short

- **The sea now remembers the weather the sky had.** After an hour was moved, 83 of 180 moments the sea asked for had been another weather than the sky's. Now all 180 are the same to the bit, and no fog or calm is planned twice.
- **While all sleep**, 60 times as fast, no plan is missed, on a machine whose workers take four seconds too.
- **The board and the stall, a minute after every start:** some 110 ms in one picture, nearly all of it code met for the first time. A worker now goes through it first: about 1 ms is left, then one mesh a picture.
- **A village's new day** is put up a part a picture while everybody goes on by the old day.
- **After a leap** the fog, the wind and the waves come in over about four seconds, not between two pictures.

## 1. One weather for sky and sea

- The sky keeps its last four moves of the hour, each with the world's time (`HoursHad`). The sea looks each past moment up there.
- The host sends his own list to every friend and puts it in the save (version 55). The network's number went up to 27: **a build from before cannot join.**
- Three more asked for the weather by the unmoved hour and are put right: the low star over home, tomorrow's kite, and a storm, calm or fog called by hand.
- Sleeping by itself does not move the hour. Washing up, the first day's end and an hour set by hand do.

## 2. While all sleep

- Plans are asked for further ahead the faster the world runs: 3 minutes as one walks, some 15 at the fastest. With the old two minutes the same test misses 820 plans.
- Half an hour of the world asleep costs the workers 0.7 s of one core.
- Found on the way: the sea worked its memory out twice in every picture, some 3 ms. Asleep it now does so each 16 s of the world. The look for a storm's signs is a worker's.

## 3. What was left for whoever walks

| What | Before, .NET | Now, on the thread that draws | What only Unity can tell: the mark |
|---|---|---|---|
| `TradeInPlay.Update` | some 110 ms the first time | about 1 ms, then a mesh a picture (65 KB at most) | `TradeInPlay.Stands`, `.Begun`, `.Errands`, `.Show`, `KitComes.Raise` |
| `HandsAndPurses` | the same first time | one thing a picture, 1.3 ms at most | `HandsAndPurses.Make` |
| `VillagePeople.Update` | 23 ms of plain code the first time; the rest is Unity's | 0.5 ms as all go over; bodies near by are kept, not made anew | `VillagePeople.Beasts`, `.Crowd`, `.Lives`, `.Laid`, `.Leaves` |
| `PlantsStep.Draw` | 1.8 ms if all of home's 25,000 plants change at once | 1.5 ms for 20,000; a new kind of plant a picture | `PlantStand.Gather`, `.Send`, `FloraStand.Gather`, `.Send` |
| `UnderfootStep.Draw` | small | lists ready from a worker; one piece of ground a picture | `UnderfootStep.Taken`, `.Look` |
| `BankReader.Update` | every sound ready in one picture | one sound a picture; a piece of a bank 0.12 ms | `BankReader.Made`, `.Read` |

**For plants, stones and sounds the cause is read from the code, not measured:** their sums are far too small for the 73 to 80 ms in the logs. What is left there is Unity's: buffers, materials, a shader's first use.

## 4. After a jump or a load

- A jump or a load that waits for its plans shows nothing: that was so before.
- Any other leap did show: the wind fell, the waves sank and the fog stood there within a picture or two. Not rare: of 64 random leaps, 25 land in fog or haze and 39 where a calm or a fog stills the wind.
- Now all three go over in about 4 s and are exact from then on. For those seconds two players may differ.

## Proved

- New tests: `HoursHadTests`, `NoStopsTests` (asleep), `SeaMemoryTests`, `TradeReadyTests`, `PeopleReadyTests`, `PlantsComeTests`, `MadeInTurnTests`. The 2 ms bound is held in the last four.
- Unity's compile without Unity, all 88 assemblies; the lint: no errors.
- The core's tests: every project but four whole. Of the joined islands, the 25 classes that name something changed here and some 12 more; of the island maker only its list of places; `Tests.Landplan` and the old `Tests` not run. The long weather tests, all 30.
- **Red: two, neither from here:** the tools' test of paths, over a file named in `kept-on-disk/README.md`, and `PlaceListTests` over `tools/kit-bench/Meshes/Program.cs`; the last round named it too.
- **Not finished:** `TheWholeVoyageTests` takes more than ten minutes here; what ran of it was green.
- Mended in passing: a test of the showers asked for a calm at a fog's place and failed after certain others, before this branch too.

## What is not right

1. **Nobody has seen it.** The new order of a village's day, and the stall that appears mesh by mesh, are compiled and not run.
2. The board's tokens now change some 20 pictures late, a third of a second.
3. A new island's plants come kind by kind over up to half a second when first seen.
4. Asleep, the waves of a boat made fast follow the wind in steps of 16 s, blended.

## For the PC

```
node tools/measure/play/stops.mjs out/stops --before <the old Boat.exe> --after <the new Boat.exe>
```

- It walks the valley and the castle town. **The board, the stall and a village's new day are at home:** for those start a game with `-frame-watch 0.025`, stay by the village three minutes, then move the hour past midnight, and read the `FRAME SLOW` lines.
- By eye: the stall and the board whole; nobody and no animal blinks out as the day turns; no jump of the sea when washed up.

Without Unity: `dotnet run --project core/Experiments/NoStops -c Release -- sleep` (or `leaps`, `plants`, `trade worker -trade -home-village-made`).

## What comes next

1. The PC's command and the three minutes at home.
2. Whatever mark comes out on top there: my guess is a plant's or a stall's first material.
3. `NetBoat.Update` and `PauseMenu.Update` stay as the last round left them.
