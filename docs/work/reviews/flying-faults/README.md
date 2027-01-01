# What the film of flying still shows

Brief 674, 31 December 2026, branch `bugfix/1762-flying-faults`, from `stack/play-full-speed-5`. Issue #1762. **No Unity was here:** everything was drawn on the benches by the game's own shaders. Nobody has flown it, and no frame was timed.

**In short.** The bare dark block was the forest island. The far woods of brief 643 had passed it by: until it stood, it was one nearly black blanket over ground and treetops, hollow inside. It is now a wood on its own ground, and nobody can fly into it. Of the 18 faults, 11 look mended, two of them by this branch; one is partly mended, one is still there, one waits for a recording on the PC, and four cannot be told without Unity.

| Met before it is raised, 350 m off | |
|---|---|
| before | ![](forest-350m-before.jpg) |
| now | ![](forest-350m-after.jpg) |
| the raised island, for comparison (the bench does not draw its cave) | ![](forest-350m-raised.jpg) |

## The 18, as they are today

"Seen" means drawn on a bench from this branch. "Second film" means the curator's own look at the build of ff6e21f9c, in the issue.

| | Fault | Today | How I know |
|---|---|---|---|
| 1 | An island met at full pace is a bare dark block one flies through | **mended here** | seen; the flights below |
| 2 | Five freezes in the first run after a build | **waits for the PC** | the means are built, but only the Mac has its recording (`StreamingAssets/FirstMet`) |
| 3 | A freeze of 0.26 s, two of 0.07 s | better; **not to be told here** | second film: 0.08 s, and 78 ms at 108 s. Fogs and calms are planned on a worker since (638) |
| 4 | The whole sea changes at 9 m | mended | second film |
| 5 | Home's reef appears in one frame | mended | second film: it fades in |
| 6 | The rising sun is a flat disc with no glare | mended | seen: a white-hot sun with its glow (#466) |
| 7 | Low islands from high up are flat mats | mended | seen from 500 and 1,000 m: green, with their shallows |
| 8 | A pale column with dark flecks behind home | **probably mended; not to be told here** | home had two smokes, one over its middle; that one is gone (fec3b7173). What the flecks were I do not know |
| 9 | Ripples like fingerprints from 500 m | **partly** | seen: gone in a wind; faint whorls are left where a calm mirrors a bright cloud |
| 10 | A milky sheet with no waves | mended | seen: a calm's edge is soft and winding from high up |
| 11 | The forest close to: few flat faces, bare orange ground | mended for the raised island | seen: leaves with drawn edges. The orange is its fallen leaves |
| 12 | White striped boxes by the arch | mended | second film |
| 13 | The arch's rock: smooth slabs, thin spikes | rebuilt in lava flows; **not to be told here** | its write-up (#1660); I did not draw it, and whether that came before or after the film I could not find out |
| 14 | The wake a white net with a hard end; a storm cloud cut straight | mended | seen: torn strands that thin out; a storm with rounded sides |
| 15 | A see-through cloud with upright streaks | **still there** | seen, below |
| 16 | Home's fall a smooth bent pipe off the rock | the fall itself since #1709; its steep streams **mended here** | seen |
| 17 | Small clouds' shadows are round blots | mended | seen from 500 and 1,300 m: soft and uneven |
| 18 | Under water: one blue, no fish | **not to be told here** | the clearer water is on in every game now; I drew nothing under water, and no bench shows whether fish come |

## What was mended

**The forest island from afar.** Its 2,802 trees stand by themselves, each on its own trunk with leaves where the real tree has them; the ground has the raised island's colours; crowns are closed from below. 67,278 triangles in one draw, where it was 11,297, and it is in sight from home: **the frames there are the first thing to measure.** 0.2 to 0.3 s on a worker.

**Solid.** Over an island that is not raised yet, a flier is carried up its slope and stays 4 m over it, also at three times full pace. Over a raised island nothing changes: one still flies through it, as was decided.

**Home's streams.** Where they come down steeply they were an even band. They now run from 1.2 to 7.6 m wide, stray to the sides and lie on the ground.

![Before on the left, now on the right](home-streams-from-the-air.jpg)

**Two faults of the benches,** which looked like faults of the game: home's cliffs seemed to have holes from the air (473 dots in one picture, now 12; 699 in another, now 0), and a calm seemed to end along a ruler.

## Is something there at every moment?

A new program flies in real time with the game's own workers and notes what each island shows. On four cores, everything new on:

| Flight | Pace | Islands in sight | Nothing drawn for over 0.1 s |
|---|---|---|---|
| home to the forest island | 360 m/s | 41 | none |
| home to the pines, 26 km | 1,080 m/s | 85 | none |
| home to the great jungle, 30 km | 1,080 m/s | 99 | none |

The longest was 0.09 s. A 360 m/s flight to the pines had them raised 1 km out; it counted the start-up seconds too, so it is not in the table. A last flight was cut off by its time limit. The flight begins after 12 s at home. The raising on the game's own thread is reckoned as 2 s, not measured.

## Three strangers and one flight

60 stills over the forest island, a quarter of a second apart, as if it were never raised: [first half](flight-1.jpg), [second half](flight-2.jpg). **None saw anything pop, and none found a sure hole in the land.** Two saw small pale specks between crowns.

- All three were bothered by pale trunks that looked like bare poles, and two by the tallest tree's hair-thin trunk. Both were mended afterwards, and the sheets show that. **The strangers did not look again.**
- Left: crowns are large hard triangles when one flies through them; the shore's rock is smooth; the round bay and its white edge are the bench's stand-in sea.
- The change from the far wood to the raised island is not in the flight: the bench cannot draw this island's cut cliffs.

## Still there

**15, for whoever has the clouds.** In a broken overcast at first light the holes in the deck have pale, upright rims, like marble. It comes with the fluffy clouds and is not there without them. I did not touch it.

![](still-there-cloud.jpg)

`BENCH_AS_PLAYED=1 node tools/sky-bench/bench.mjs draw --out a.png --hour 6.6 --eye 200 --x 41200 --z 72 --yaw 60 --pitch 14`

**9.** A wider bend of the waves takes the whorls away and brings regular stripes back (one wave's share of the pattern 0.07 before, 0.24 and 0.44 after), so I put it back.

**The curator's own list,** left from the second film and not looked at here: the horizon that tilts to level in one frame at 22.68 s, a step in the sea's shade at 61.98 s, held frames at 60 and 147 s.

**What the reference film has and ours lacks** was not worked on: spray and streaks at speed, a flier with a body, higher waves when skimmed, a torn water line on coming up.

## Proved

All 88 assemblies compile as Unity does it; the lint ends "no errors". Green: far shapes 61, player 853, forest and leaf shapes 73, the far woods and the forest island among the islands 32, home's fall 6, the sky's forest cap 29, the parts without the plan 20. No shader was changed. The whole suites of the islands, the land and the island maker were not run.

## What comes next, on the PC

1. Frames at home, looking toward the forest island, against the build before.
2. Fly to the forest island at once after a start, at full pace: a wood, solid, and no jump when it is raised.
3. Record the shaders' forms for Windows (fault 2).
4. Film the flight again for 3, 8, 13 and 18.
