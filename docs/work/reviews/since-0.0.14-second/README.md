# The second reading of what is new since 0.0.14

Brief 538, 30 December 2026, branch `review/since-0.0.14-second`, on top of the first reading. Six commits of mends, nearly
every fault with a test (not the one material a scarred island left behind at each visit). **Nothing was seen in Unity and there are no pictures:** no Unity is here, nor the tools the picture
benches need. Three mends change what one sees and want a look first (below, "Look at these").

## Mended, worst first

**For everybody, with the switches as they come:**

| What the player saw | How to see it | Where |
|---|---|---|
| Villagers, animals, sounds, storms and creatures that waited after an earlier save was opened, until the clock was back where it had been | Open a save from some minutes earlier the same day | `World/WentBack`: one call when the clock goes back, 26 parts take it |
| A block fallen from a cliff could be walked through, and an unseen one stopped you where the last had lain | An island with a fresh scar: see a block at rest, sail 500 m off, come back an hour later; or open a save | `Land/Raising/ScarStones.cs`, `LandPlan/ScarFalls.cs` |
| No driftwood, weed or shells on the high-water line of the planted islands, no fallen palms, no bushes on their broken cliffs. The docs say they lie there; they were worked out and never drawn | Land on any ordinary island | `Land/Raising/PlantsStep.cs` |
| A thunderhead far off turned and swapped its lumps in a moment | Two storms in sight, sail so that the other comes nearer | `Sky/StormsAfar.cs`, `StormAfarShape.hlsl` |
| High veils, rain and a storm's ragged base jumped in one frame | Once in four hours or more of the weather's time | sizes in four sky shaders |
| Under water near the ice wall its mirror lay over everything and could flicker | Dive there in a calm | `Ice/IceWall.cs` |
| Memory grew with each find taken, thing carried, raft step, iceberg and calved block, and with short sound loops | One long sitting | `Kit/Drawn/OwnMeshes`, `Sound/Voices.cs` |
| Two loud splashes and a thump as one wades ashore, long after a jump into the water | Jump off the dock, swim, walk out | `Sound/HandsAndFeetHeard.cs` |
| The light on a whale's back jumped every ten minutes | | `Whale.shader` |

**Only with a part that is off:**

| What the player saw | Switch | Where |
|---|---|---|
| In the sea before the cave's mouth one fell, was set back and fell again without end | `-city-in-the-cave` | `LandPlan/Hollow/WaysHere.cs` |
| Light under the stem island, the water floor of an air bell and a beast's shiver jumped every ten minutes | `-stem-isles`, `-the-deep`, the dinosaurs | three shaders |

**The tools:**

- The page of tomorrow's kite is made from develop again. So is the walking page, which could not be made either.
- Nobody could climb a ladder on the walking page or the cave city's page. They can again.
- A scripted trip on a raft more than some 10 km from home could wait for ever at its end.
- New tests: every page's rules are turned (45 s), every page's own project compiles (6 s with the core built), every page finds
  in its rules what it asks of them. Making all pages in full takes about a quarter of an hour, so no test does that. I
  made these by hand and all came out: lamp, stem, erosion, hollow way, black river, cut, deep, hollow, fresh city, kite,
  walk (home only), and the three by ear.

## One rule for the clock going back

A part that remembers a moment takes `IRemembersTime` and says `WentBack.Tells(this)`; it is told before the save's parts
are loaded. `tools/work/rules/clockback.mjs` fails a new part that remembers a time and does not. 95 parts are listed with
a reason in `tools/work/clock-back.txt`; five of those reasons are "another branch holds the file" and still need it: the
trade, the slip, the beach's gulls, the next gust of hurrying wind, and what a storm at home is still due to take.
A meteor or an iceberg that was falling as the save was opened hangs until the clock is back (`Meteors.cs`, `Icebergs.cs`).

## Look at these

1. **An ordinary island's beach and broken cliff.** The mend adds things to every one of them: 83 to 334 pieces on the
   beach of the three I counted. Is it as wanted, and what does a frame cost?
2. **A storm far off and one near.** Its shoulders stand another way than before, and the veils' grain is up to a sixth
   finer or coarser.
3. **The sea before the cave's mouth** (`-city-in-the-cave`): swim in and out.

## Left, for these files belong to other branches

- **Worst: rocks go speckled black close to the eye, far from home.** On by default. `Land.shader`, `StoneWorn`, works
  out the slope from the place in the world. Past some 12 km the place no longer changes from one pixel to the next, the
  area is nothing and the normal is no number. By a sum in 32-bit numbers, one pixel in four 12 km out at 0.7 m from the
  rock, four in five at 80 km. The mend: hand it `input.fromEye` for `ddx`, `ddy` and `fwidth`, as line 476 does, and
  keep `n` where `area` is 0.
- **All heaped clouds swap their bumps in one frame** each 18.5 hours of the weather's time. `Sky.cs`:
  `now * 1.5 % 1e5` should be `% 1.2e5`.
- **The fibres of the high sheet** still jump as the drift goes round: they are read across the wind, where no size helps.
  They need the drift told along the wind, from `Sky.cs`.
- **On the hill above the cave** (`-city-in-the-cave`) the cave's rule may hold where one walks in the open. Likely, not
  shown. `SailorCave.cs` or `HillInWorld.cs` should ask for the ground overhead.
- **The whisper of running sand is gone** after a headset is pulled out (`SandHeard.cs`). The gap note between the
  spires likewise (`GapsHeard.cs`, `-spire-isles`; no other branch holds that one).
- The dust in a dark place's sunbeam jumps once an hour (`DarkPlacesShown.cs`, `-dark-places`).

## Small, not mended

- Nets and cloths in the city under the sea throw a solid, still shade (`DeepHouse.shader` borrows the kit's passes).
- The gorge's rope bridge has no depth pass, so a mountain cloud or the sunset's blue may lie over it (`GorgeThings.shader`).
- The drifting ice mixes the scene's places with the world's where the scene is shifted, which only a city's own scene is.
- Water running off a whale still changes its pattern every ten minutes.
- The clouds on the walking page are turned from an older sky (so before me too). `node tools/walk-page/clouds.mjs` needs
  a machine with dxc and spirv-cross.
- `tools/walk-page/shaders.test.mjs` fails, as it did before me: some page files do not hand their shaders out.

## Checked

All 79 assemblies compile. Every shader touched compiles for Direct3D 11 and Metal by the newer compiler (764 forms; the
great ones in pairs of words). **The older Windows compiler was not run.** The lint ends "no errors". Of the core's tests
I ran the classes round what I touched, never the whole sets. Most new tests were seen to fail before the mend. A few only
read the text of a script or a shader (the meshes, the sound loops, the clock's wraps, what the planted islands draw):
they hold the line, not the look. The pack hunt's I did not see fail.

## Read, and not read

- **Shaders:** all in the game's module folders, by three readers at once; each finding was looked up again before it was
  mended. No loop without an end was found, and no half precision for a place or a time.
- **The cave body and hands** (`Play/Cave`): whole. No player meets them yet, only tests and pages.
- **Plants and cliffs:** the steps that raise them, the cliffs' stream and solids, planting. **Not read:** the plants' shapes,
  the grass's plan, the shore's, garden's and zones' flora, most rock shapes, gorge rock, erosion.
- **Sounds:** the ears, mixers, loops, and most recipes. **Not read:** the songs', cave's and river's recipes, the piece tables.
- **The measurers:** what is new since 0.0.14. **Not read:** the older ones, and the tools in `tools/measure`.
