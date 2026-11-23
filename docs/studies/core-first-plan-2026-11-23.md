# The world first, Unity last (2026-11-23)

The user, 2026-11-23: "what else can we do here outside of Unity? I'd like to make sure we've got a very clear
path and the Unity becomes the last build bit of polish, but we should be able to have a full world and all of
this, everything decided and defined and set up before we get to that point."

**The rule this plan follows:** the world is data and rules in the core (`dotnet test core`, no Editor); Unity
draws it, makes it feel right and plays it with friends. Every system below ends with three things: its plan in
plain C# under `Scripts/`, tests in `core/Tests/`, and a way to look at it without Unity (the island tool, the
chart in `tools/atlas/`, a printed table). A Unity task then starts from a decided, tested plan and only has to
draw it.

## Where we stand

Decided and built in the core (D23 to D31): the goals module (deeds, asks, coins, stalls, hirelings); the island
maker (21 biomes, balanced; 9 landforms; five sizes; a landing on every island); sites in three tiers with points
and rules; great sites spread over the world; five great cities, sea lanes and traders; earthworks, streets,
ramps, paths, farmland; cave mouths with a gap-free seam; the seascapes; the chart.

Not yet joined to the game: everything above. The game still raises D13's four kinds of island in 6 km squares.

## The horizon (D31): how many islands you see

`dotnet run --project core/Islands -c Release -- horizon` counts, from 3,000 points at sea, the islands whose top
clears the curve of the world from the eye, stands out of the haze (contrast over a fifth: 60 km reach clear,
18 km damp) and is wider than 0.1 degree.

| from the deck (2.5 m), clear air | none in sight | median | most |
|---|---|---|---|
| today's squares, 2,000 km world | 0% of the sea | 17 islands | 29 |
| seascapes, 2,000 km world | 6% | 7 | 74 |
| seascapes, 600 km world | 25% | 2 | 29 |

By seascape, seascapes on the 600 km world: **open ocean** none in sight 43% of the time (median 1);
**scattered seas** median 5; **archipelagos** median 18. On the 2,000 km world the same: 11%, 19 and 51.

Why the radius matters as much as the layout: from the deck the horizon is 3.2 km at 2,000 km and 1.7 km at
600 km; a 40 m island top clears it to 15.8 km and 8.7 km, a 200 m peak to 31.4 and 17.2. The haze barely
matters next to the curve (clear and damp days differ by one island). So "a sea where you lose sight of land"
needs either a smaller world radius (B181's 600 km, which F01 moved to 2,000 km for the far field's look), open
ocean broader than about 60 km, or thicker everyday haze. **The user's call** (K01).

## The radius, tried as an experiment (the lead's answer, 2026-11-23)

The lead: going back to 600 km is about a day's work and a two-way door (saves keep their own radius); little was
tuned by eye at 2,000 km beyond three distances in km (the far cloud band at 60 km, the near water's fade at 2 to 3
km, the seam's 20 km fade) and the kept frame-rate lines and known lists. The user: experiment.

`islands dials` (from the deck, clear air, on the seascapes):

| world | dial | open ocean, none in sight | scattered, median | archipelago, median |
|---|---|---|---|---|
| 2,000 km | as built | 11% | 20 | 51 |
| 2,000 km | everyday haze 15 km | 11% | 19 | 51 |
| 2,000 km | lower islands (peaks x0.6) | 24% | 13 | 36 |
| 2,000 km | half the scattered islands | 16% | 16 | 48 |
| 2,000 km | all three | 30% | 10 | 34 |
| 1,000 km | as built | 30% | 9 | 28 |
| 600 km | as built | 45% | 5 | 17 |

Haze does almost nothing (the curve hides islands first); lower islands do the most. At 2,000 km the three dials
together reach what 1,000 km gives as built. The next step is the lead's: a second column of the horizon set at
1,000 km and at 600 km, and the user plays both.

## The path, in order

Each step is core work unless it says Unity. The order puts what decides the most first.

| # | Step | Decides | See it with |
|---|---|---|---|
| K01 | **The world's layout decided**: the seascapes' shares and pattern, the world radius (above), the world's size (240 × 120 km, or bigger with the same island count); archipelagos as regions with a people of their own and a biome family | how voyages feel; how many islands there are | `horizon`, the chart |
| K02 | **The bridge into the islands' plan**: `IslandPlan` answering height, grounds and plants from an `IslandShape` for every placed island, home, the wreck and the forest island kept; tested in the core height for height. In Unity it lands as raising steps (`Scripts/Land/Raising/`, one file a feature, ADR 0022): the ground step reads the plan as now, and new steps bring the biome's grounds, the sites, the ways, the fields and the anchorage's buoy; only the cave mouth needs one hook in the ground step, to leave its cut cells out | that Unity raises exactly what the chart shows | `dotnet test core`; then Unity raises it (I01) |
| K03 | **Site interiors as plans**: a graph of rooms, passages and levels for every site kind (a cave network's chambers and sea mouth, a castle's halls and keep, a tower's floors, a city's districts, streets and blocks, a village's houses), each room's size and what is in it, laid on the island's ground | what every place holds before anyone builds it | the chart's close-up as floor plans |
| K04 | **People and their days**: who lives at each settlement (a number by its size), their jobs, where each is at each hour (a timetable from the seed, D2), what they ask (D23's board filled from them); the traders' cargo and prices along the lanes; the hirelings at each dock | a living world that is the same for every player | a table by settlement; the chart's people layer |
| K05 | **The economy run for a year**: every stall, trader and village working day by day from the seed; prices settle, nothing runs away; the coins a crew could earn an hour by each ask kind | that money means something | a year's report |
| K06 | **Asks on the real world**: `IAskWorld` from the layout and sites (a raise ask names a real wreck at a real place, a hunt a real beast's island); chains of asks as stories; the song's verses made from real landmarks and warning signs, with a solver that proves each song can be followed from its verses | why you sail where you sail | the chart's asks layer; the solver's report |
| K07 | **Seeing and charting**: the horizon census as the rule for what can be seen from where (D2: no chance, only what the curve, the haze and the night hide); Sighted and Charted deeds; the chart a crew draws as data, with its errors (dead reckoning) | discovery first, mapping after | a voyage's chart beside the true one on the chart page |
| K08 | **Sailing times between everything**: the quick run (`core/World/QuickRun.cs`) sails each boat between islands in the seed's weather: hours by raft, canoe and ship, the lanes bent round land | distances, deadlines, the economy's pace | an hours table; travel times on the chart |
| K09 | **A crew played by the core**: a bot crew takes asks, sails by K08's times, earns, hires, buys the ship, finds verses; run for a hundred game days | pacing: hours to the first ship, to the first verse, to the city | a run report |
| K10 | **One save and lockstep for all of it**: the journal, hoards, charts, people's state and the world's changes in `SaveGame`; a hash of the world's state per tick shared between peers | that two friends see one world | `SaveGameTests`; a determinism test |
| Unity | **The last mile**: raise the islands from K02, the sites from K03 as kit recipes (D18), cave meshes from `CaveMouth`, people walking K04's timetables, the chart's look as a thing in the hand, sound, feel, frame rate | how it looks and feels | the game |

What stays Unity's even in the core-first plan: anything judged by eye or hand (looks, sound, the feel of
sailing and walking), frame rate, and two players on two machines.

## Facts from the curator session (2026-11-23) the plan now fits

- The world wraps at 240 km and is drawn on a 2,000 km radius (ADR 0020): the census's default.
- The ship (ADR 0021) draws 2.9 m and turns in about 115 m: D32 gives every island an anchorage and every great
  city a quay, and proposes how the canoe and the ship are earned (B266).
- Islands are raised in steps (ADR 0022): K02 lands as new steps.
- A far boat rides its host's sea (B271) and the sea doesn't yet repeat exactly at the seam (a fade of about 20 km
  either side): traders on the lanes (K04, I06) should be drawn as far boats only once B271 is mended, and on seed 1's
  seascapes the nearest great city stands 20.7 km from the seam, just outside the fade (worth a rule if the seam
  stays faded).

## What the user decided (2026-11-23)

- **Combat (D25):** creatures and boats. Supersedes D5.
- **The boats (B266, D32):** raft, then the village's canoe, then the ship from a great city's shipyard.
- **The sea (D31):** seascapes: open ocean, scattered seas, archipelagos.
- **The money (D23):** metal coins, bronze, silver and gold.
- **Islands, sites, great sites, shaping, balance (D24, D26 to D29):** accepted as they stand.
- **Next:** the bridge into the game (K02): its core half is built (`MadeIslands`, `IslandPlan.Source`,
  `MadeIslandsTests`: every island the plan finds is the made one, height for height); the Unity half is I01.
- **Open:** the world radius (K01), asked of the lead: can a new game go back to 600 km without huge rework?
