# The three cities, seen on the PC: how a round is made, what is mended, what is open

24 December 2026, afternoon. The city above the clouds was seen in Unity for the first time and walked; the cave's ten eyes were only looked at; the deep not at all. Branch `pc/three-cities-walk`.

## A round: 3 to 4 minutes

```sh
node tools/make/compile.mjs                                     # add "build" only when a scene part changed: 3 to 5 min more
node tools/make/build.mjs --mountain --direct3d12               # 2 to 3 min (unity/docs/newer-compiler.md)
node tools/make/three-cities.mjs --only clouds                  # a copy to walk in; --again if the town itself changed: 30 s
node tools/make/three-cities.mjs eyes clouds --detail 1         # the page's sixteen eyes, at their hour, with times
```

- **Ask the running game, do not guess.** A file of lines is played by a scripted player (`-cap-town-try <file>`, `Measure/CapTownTried.cs`) in any kept town, in the town's own metres: `at`, `look`, `go`, `keys`, `hour`, `shot`, `fps`; `casters` names who throws the sun's shade, `casts off <part of a name>` stops one kind, `bias` sets the sun's two pushes. Eight pictures of one eye in one run found what three guesses had not.
- **For a film:** `rate 60`, `glide 1.1` (the eyes turn slowly), `watch <x y z seconds>`, `sound <name> <seconds>`; ffmpeg's `gfxcapture=window_exe='(?i)Boat.exe'` takes the game's window alone.
- Close the Editor before a game runs. Compilers at the lowest priority starve beside anything else: opening then takes 4 minutes and not 40 seconds.

## Mended

| What one saw | What it was |
|---|---|
| Every picture faced the rock | The tool's, not the town's: it looked north at each eye |
| Rows of light dots on rock and ground at a low sun | The holes a low sun gets through hills and crowns (`LowSun.hlsl`): 38 km from the world's middle the noise fell into rows. The lattice begins again every 1024; rock has no holes at all |
| Nights with black round every lamp | The page's lamps reach 13 m and are far stronger; so are the game's now (`PlaceGlow.reach`) |
| Brown boards, green stone, plain posts | The city has the page's own colours (`PeakColours`), and up to nine stuffs a square have their grain, not three (162 to 249 draws for 122 to 187) |
| Noon from straight above, the houses in shade | The city lay as far south as home. It lies at (-19000, 33000) now: noon 48 degrees high, 38 km from home, 23 km short of the ice |
| The inside of the cloud flat navy | It is lit by how high the eye is (`MountainCloud.hlsl`, `LitWithin`; `InTheGrey.hlsl` says how deep it is in it, the sky's own shader too), and what is over 85 m off is gone |
| Who left the basket on the way fell for ever | Only who stands in the basket is left out of the rule of the edge; a stop of the way up bears only who is within 25 m over and 5 m under its ground |

## Open

- **Faint hard edges in the grey** where rock far off ends and the sky begins: 3 of 110 steps apart, 10 before. Both have the same light now (`WithinLit`); what is left comes after it.
- **The needles near the town** are the isle's ground, a point every 10 m on an upright wall: saw's teeth. Their light is softened; the shape wants the rock's own skin at 8 m.
- **Small dark dashes on rock** the sun only grazes (the ladder way at half past four): the rock's shade on itself. A push of 6 to 30 cm where the shade is read did not cure it.
- **A slit between two houses** south of the lift at 146.6, 4, 86.8: one falls and is set back.
- **The cloths** have a boards' seam in their grain. **The people** wear the plain coat.
- **The way up** (`-the-way-up`) was built and never walked. Its rule of who it bears asks the height now.
- **Seven modules' counts** stand higher than develop allows (`tools/work/inside-known.txt`, `browser-first.txt`, the commit before round 1): to be brought down before the cities go to develop.
- **Not run on this branch:** the Editor's tests, two players, low detail since the colours, any build by the older compiler.
