# #1295: a calm as a drifting disc of glassy water

**The question:** would a calm as a disc of still air (2 to 8 km across, drifting under 1 m/s, some following a middling
or great storm's track, its water glassy with the ripples stopping at a sharp edge) be seen in time for a crew to
skirt it? Today a calm (`Calm`, B59) settles over a fixed site for 4 to 8 minutes. Its still water fades in over about
4 km, so there is no edge to steer by, and the crew feels it coming only as the wind easing.

**Verdict: only the pictures can tell, and they are ready to take.** Since 2026-12-22 the discs are in the game behind
`-calm-discs` with their glassy water drawn (below, "The discs in the game"). Nobody has seen them drawn yet. Outside
Unity the idea works, but only at close range.

- **From the raft's deck the glassy disc shows only about 0.7 km off.** The world's drawn radius is 2000 km, so from
  an eye 1.8 m up the horizon is 2.7 km away. Seen from there the disc is a bright band 1 pixel tall (at 1280x720,
  60 degrees) at 0.7 km and 2 pixels at 0.5 km. At 2 km and 5 km nothing shows.
- **From the ship it shows farther:** 1.8 km from her wheel and about 3 km from her crow's nest.
- **Seen that close, it is still in time.** Of the discs a crew saw from outside, 70 to 75% were skirted dry. In
  another 11 to 17% the crossing's end lay inside the calm, so nothing could have kept her out.
- **But skirting pays only for a crew that waits for the wind.** With nobody rowing, a calm disc on her course holds
  her a median of 30 to 36 minutes, and skirting saves 19 to 50 minutes on the worst tenth. A crew that rows
  hardly loses anything: one hand rows the raft at 4.8 knots, about what she sails in a light wind.

Whether a 1 to 3 pixel bright line on the horizon can be read in the game depends on the sea shader's far
ripples, the haze and the anti-aliasing. Only a Unity build can show that. So this is a Unity question, not a
take-it.

## What was built

`core/Experiments/E1295/` (run: `dotnet run -c Release --project core/Experiments/E1295 --
docs/research/experiments/1295-calm-discs`, about 6 minutes). It only reads the core, and every number comes from
`Seeded` or from a fixed sweep.

- **`CalmDiscTrial.cs`, the trial calm.**
  - **Its own lattice:** a lattice of sites with one calm a site in each of today's calm periods (`Calm.Period`, 40
    minutes of play). Each calm:
    - is 2 to 8 km across;
    - lasts 30 to 90 minutes;
    - drifts at 0.3 to 0.9 m/s along the steering wind, turned up to 30 degrees by the seed;
    - settles over its whole disc in 4 minutes and goes the same way at the end.
  - **Behind storms:** one in two middling or great storms (from the real `Storms.Gather`) leaves a calm where its
    rain was as it faded. That calm drifts on along the storm's track at 0.5 m/s, and it is larger the larger the
    storm was.
  - **The edge:** inside, the wind is dead to 100 m from the edge and back in full 300 m outside it. The water is
    glassy to within 40 m of the edge.
  - **The same amount of calm as today:** the lattice is spaced so that a place spends as much time in a calm as it
    does today. Today a place is in a calm 9.9% of the time; in the trial 9.6% (7.0% from the lattice, 22.7 km apart,
    and 2.7% from the calms behind storms).
- **The boats** (their real speeds from the core):
  - **The raft** sails 3.6, 6.0, 7.8, 8.2 and 8.0 knots at 40, 60, 90, 135 and 180 degrees off a fresh wind (the
    sailing.mjs table #1143 used). One hand rows her at 4.79 knots (`QuickRun.RowedInACalm`).
  - **The ship** sails `ShipPlan.PlannedKnots` (13.5, 13.9 and 14.2 knots across, broad and running). Closer to the
    wind she takes the raft's share of her reach speed, so 6.2 knots at 40 degrees and 10.3 at 60. She is rowed at
    6.27 knots (`QuickRun.ShipRowedInACalm`, one hand at her rowing station).
  - **Light wind** is 0.55 of those sailing speeds.
  - **Where the crew looks from:**
    - the raft's deck, an eye 1.8 m above the sea;
    - the ship's wheel, 6.7 m (`ShipPlan` decks plus her waterline);
    - her crow's nest, 14.9 m.
- **The crossings.**
  - **Where and when:** 12 km crossings through 16 places 25 and 50 km round home, on 8 courses. One starts every 15
    minutes over 16 days of the pace, for seeds 1, 2 and 3: 8448 crossings for each case.
  - **When she is held:** wherever the wind is under half its own. Her crew either rows (whenever rowing is faster
    than sailing) or waits for the wind.
  - **Today's calm** is the real `Calm.Regional`. The crew can only hold her course, since there is no edge to steer
    by.
  - **The discs, held:** she holds her course.
  - **The discs, skirted:** she sees a disc when its band is 1 pixel or more tall from her eye and the disc is at
    least half settled. If it lies across her way, she steers for a line 300 m clear of its edge, allowing for its
    drift. If one settles round her, she heads straight out.
  - **Choosing well** is the better of holding on and skirting, crossing by crossing.
- **`SeaView.cs`, a plain drawn view** (not the game's shader).
  - **The camera:** rays from the eye over a sea curved to the world's drawn radius, at 1280x720 and 60 degrees as
    the game's camera.
  - **The waves:** the core's waves (`SeaWaves.Build`, wind level 1.25, about 5 m/s, with the default swell). A wave
    becomes a slope where a pixel can show it, and roughness where a pixel is too coarse to.
  - **The ripples:** small ripples sized to the wind there, by Cox and Munk's measured slopes (0.003 + 0.00512 times
    the wind in m/s).
  - **Shading and haze:** a clear or overcast sky reflected by Fresnel, and haze toward the horizon.
  - **Inside the calm:** the swell alone, with no ripples.
  - **Each view** is drawn twice, with and without the calm. The measure is how many rows the calm brightens or
    darkens by 3% or more.

## What was measured (`numbers.md` has every table)

**When it is seen** (a 5 km disc; a pixel at 1280x720 and 60 degrees):

| eye | horizon | seen from | band at 2 km off | 1 km | 0.5 km |
|---|---|---|---|---|---|
| raft's deck, 1.8 m | 2.7 km | 690 m | 0 px | 0.5 px | 1.6 px |
| ship's wheel, 6.7 m | 5.2 km | 1.9 km | 0.9 px | 3.0 px | 7.5 px |
| ship's crow's nest, 14.9 m | 7.7 km | 3.3 km | 2.8 px | 7.7 px | 17.8 px |

![sight](sight.png)

**In the drawn views** (`sheet-horizon.png`, the horizon in the middle of each view, 4 times; left with the calm,
right without):

- **From the raft at 5 km and 2 km:** nothing shows. The disc is behind the horizon, or flatter than a pixel.
- **From the raft at 0.5 km:** a bright silver line 2 rows tall right under the horizon, up to 82% brighter than the
  rough sea in a clear sky and 21% brighter under an overcast.
- **From the raft at the edge (50 m out):** 47 rows of pale, smooth water out to the horizon.
- **From the crow's nest at 2 km:** a 3-row line, up to 71% brighter in a clear sky and 20% under an overcast.
- **Today's calm** shows nothing from 2 km outside its half-wind line. From 0.5 km the whole near sea is already
  fading calm: there is no line, only water slowly going smooth around her.

![horizon sheet](sheet-horizon.png)

The full frames are `view-*.png`. In each one, the inset at the top left shows the red box round the horizon, 6
times, with the calm above and without it below. For example:

![raft at 0.5 km](view-raft-0.5km-clear.png)

**Crossings, today's calm against the discs** (the raft in a fresh wind; "met" is the share of crossings that run into
a calm; every other column counts only those that did):

| | met a calm | calms an hour | held in it, median | time lost, median / 90% |
|---|---|---|---|---|
| today, rowing | 72% | 0.69 | 8.7 min | 2.9 / 6.7 min |
| today, waiting | 74% | 0.55 | 10.0 min | 10.1 / 21.7 min |
| discs, rowing, held course | 37% | 0.41 | 16.2 min | 3.1 / 13.4 min |
| discs, waiting, held course | 38% | 0.33 | 37.2 min | 35.6 / 88.1 min |
| discs, waiting, always skirting | | | | 22.2 / 75.5 min |
| discs, waiting, choosing well | | | | 20.1 / 70.7 min |

- **Fewer, longer calms.** With the same amount of calm, a disc is met half as often as today's calm. But a disc lasts
  much longer than today's 4 to 8 minutes, so a crew that waits loses much more each time.
- **Most discs met are seen first, and most of those are skirted.** Of the discs she met:
  - the raft saw 55 to 60% from outside before reaching them;
  - the ship from her crow's nest saw 57 to 64%;
  - the rest settled over her or came up before they could be seen.
  
  Of those seen, 70 to 75% were skirted dry, and in another 11 to 17% the crossing's end lay inside the calm.
- **Skirting pays a waiting crew,** 19 to 50 minutes saved on the worst tenth of crossings. Its median saving is
  small, since many of the calms she met could not be dodged.
- **For a rowing crew, holding on is as good as skirting.** Skirting costs the raft about 1 to 3 minutes at the
  median, because she rows nearly as fast as she sails. Choosing well loses no more than holding on.
- **A higher eye barely helps.** The crow's nest sees 4 times farther than the raft's deck, but that adds only a few points:
  the ship clears 48% of the calms she meets from her wheel and 48% from her nest, and sees
  60 and 61% of them from outside. Most discs she misses settle over her or come up too fast for any eye to warn her.
- The full tables (both winds, every boat and eye) are in `numbers.md`.

![calm discs over a crossing](map-crossing.png)

`map-crossing.png` shows a raft in a fresh wind with nobody rowing. Holding her course she drifts into a disc that
holds her and arrives in 125 minutes; skirting it at first sight, she arrives in 95. The rings mark each disc every 10
minutes as it drifts.

![today's calm](map-today.png)

`map-today.png` is today's calm over the same water: soft patches, with nothing to steer round.

## Why the verdict is "needs Unity"

The numbers say the disc works if the crew can read the line when it is 1 to 3 pixels tall. From the raft that
happens only within about 0.7 km. Two things outside the core decide whether it reads:

- whether the game's sea shader keeps the difference between ruffled and glassy water at the far distance (it fades
  far ripples, `FarWaves`), and what the haze and anti-aliasing do to a 2-pixel line;
- whether players notice a bright line at the foot of the horizon.

If it does not read, the calm needs another sign that shows from farther away, such as clouds standing still over
it (the sign B438 took out). Then it is worth having for the crew that waits, and costs little for the crew that rows.

## The discs in the game (2026-12-22)

`-calm-discs` is off by default, and unchanged when off. It puts two things in the game:

- **The rule** (`Sky/CalmDiscs.cs`), built earlier with its own numbers: [first-write-up.md](first-write-up.md). It is
  not the trial above but close to it: discs 2 to 8 km across, still for 30 to 90 minutes, some left by dying storms.
  Their edge is sharper: the wind goes from whole to none over 300 m, where the trial took 400.
- **The water** (`Sea/PlaceWind.cs`, `Sea/Shaders/PlaceWind.hlsl`). The sea's shader drew a calm only as a moment that
  passes over the eye, so a disc ahead never showed. Now each disc near the view is a place on the water. Inside its
  edge the small waves all but go, with the gust patches and the whitecaps, and the sky stands in the water. The edge
  comes on in oily patches, as today's calm does. #1183's lee uses the same code, and the checks are in
  [its write-up](../1183-wind-shadow/README.md).

The sails feel the wind the water shows. From inside a disc the water past the edge is drawn ruffled by the wind that
blows there. With the switch on, looking for the discs takes 0.03 ms each half second and took 1.1 ms at worst in
2,400 looks near a disc, on a busy Mac.

## What waits for Unity and for players

1. ~~The disc behind a switch, its water drawn.~~ Done, above.
2. **The pictures.** Take the eight views twice and set the two takes side by side:

   ```
   node tools/views/views.mjs tools/views/sea/e1295-calm-disc-views.txt <folder>/off
   node tools/views/views.mjs tools/views/sea/e1295-calm-disc-views.txt <folder>/on --game -calm-discs
   node tools/views/views.mjs compare <folder>/off <folder>/on
   ```

   They hold a disc 5 km across with its near edge 0.5, 1 and 2 km off, from the raft's deck and from the ship's wheel,
   once under a grey sky and once from 480 m up. A views file can hold a disc anywhere, with
   `calm=<km>@<bearing>:<km across>`. A player at 1440p sees twice the pixels in the table above, so take them once
   with `--game -views-saved --game 2560x1440` too. Does the bright line under the horizon read at 0.5 to 1 km from
   the raft?
3. **A play:** a crew in the raft, nobody rowing, sails toward a disc. Do they see it in time to turn?
4. If the line does not read: try a sign seen from farther (still clouds over the disc, or a pale sheen on the
   horizon), and run these views again.
5. Only then a real task: discs in place of `Calm`'s fixed sites, following the storms, with the kept numbers it moves
   re-recorded in their own commit.
