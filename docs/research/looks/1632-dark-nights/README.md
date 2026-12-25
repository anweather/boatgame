# A night with no moon as dark as its sky (#1632, D60): `-dark-nights`, off

Drawn without Unity by `tools/sea-bench/night-views.mjs`, `tools/kit-bench` (the village) and `tools/sky-bench/night.mjs` (the sums). Left as the game is, right with the switch, 1280 by 720 each.

- A moonless midnight: [deck](deck.jpg), [sail](sail.jpg), [the beach by the village](beach.jpg), [the same with a torch](torch.jpg), [what lies round the torch](down.jpg), [a storm sea](storm.jpg),
  [from 250 m up](high.jpg), [the reef 150 m off](surf.jpg).
- [Half a moon](half-moon.jpg) and [a full one](full-moon.jpg): deck, sail, beach, storm, 250 m, reef. Noon is the same file to the byte in all six views.
- [The village](village.jpg) from the sea, its fire, and its people at 19:36. The kit bench's own lights, the sky's light on things set by hand to the two numbers below: it shows what stays seen, no more.

## The cause, measured

The mean brightness of the sky over the line, in the shader's numbers. "Stars" is the stars' and the Milky Way's part of it.

| | the sky one sees | its stars | the small picture before | its stars | after | its stars | light on level ground before | after |
|---|---|---|---|---|---|---|---|---|
| midnight, no moon | 0.0153 | 0.0048 | 0.0895 | 0.0790 | 0.0166 | 0.0061 | 0.0985 | 0.0089 |
| dusk (18:42), no moon | 0.0151 | 0.0045 | 0.0840 | 0.0735 | 0.0164 | 0.0058 | 0.0927 | 0.0099 |
| 21:00, half a moon 44 degrees up | 0.0047 | 0.0001 | 0.0812 | 0.0584 | 0.0528 | 0.0048 | 0.1024 | 0.0578 |
| midnight, full moon | 0.0073 | 0.0000 | 0.0747 | 0.0401 | 0.0748 | 0.0031 | 0.0998 | 0.1026 |

- The small picture held 13 to 16 times the starlight one sees. The Milky Way does not gain: it is a brightness, not a dot.
- Under a moon the sky one sees is `-moon-silver`'s dark one, which that picture has never had. D60 leaves a moonlit night as it was, so there the moon gives what the stars lent, evenly: the full moon's row is
  as before on purpose, and holds more than the sky one sees.
- The game itself was measured at 0.056 (#1537), the bench gives 0.0985 for the same night; the share, not the number, is what was matched (0.09 of it).
- Of what is left at a moonless midnight 0.37 is kept (`DarkNights.Moonless`). Without it the ground would have 0.024: the rest of the ten times is the light under the line, by which the evening's look raises the shade.
- **A fault that goes with it:** before, the light on things fell to 0.055 at 18:24 and rose again to 0.098 by 18:48. Now it only falls: 0.081 at 18:12, 0.022, 0.012, 0.009. A moon rising at 01:12 takes it from 0.0087
  to 0.0118 when 6 degrees up and 0.0169 at 11 degrees.

## The pictures' means, of 255

"Third column" is the sheet the user chose from, made again here: today's night with only the light on things at 0.09.

| | no moon: before | after | third column | half: before | after | full: before | after |
|---|---|---|---|---|---|---|---|
| deck | 29.7 | 9.8 | 12.0 | 29.6 | 22.5 | 32.5 | 32.6 |
| sail | 32.5 | 17.4 | 18.8 | 25.1 | 19.8 | 28.3 | 28.2 |
| beach | 31.5 | 13.6 | 14.4 | 27.8 | 21.4 | 30.5 | 30.8 |
| storm sea | 21.5 | 16.0 | 19.9 | 20.0 | 17.9 | 21.1 | 21.6 |
| from 250 m | 21.5 | 15.7 | 19.7 | 21.2 | 17.9 | 24.6 | 24.8 |
| reef, 150 m off | 22.7 | 11.7 | 15.3 | 19.9 | 15.1 | 22.4 | 22.6 |

- The full moon is within one level everywhere.
- **The sea is not within two of the third column: it is about 4 darker.** In that sheet the sea still mirrored the too large stars. Mended as the task asks, it mirrors the sky one sees.
- The views are not the write-up's own (`palm`, `deck bow`), so its five numbers can only be checked by the game.

## The horizon's rules on it (`line.mjs --dark-nights`)

| view | sea over the sky at the line, before | after | flat, before | after |
|---|---|---|---|---|
| dark-2000-deck | 0.8 | -15.1 | 0.0 | 0.1 |
| dark-0000-deck | -4.3 | -20.4 | 0.1 | 0.1 |
| dark-0000-250m | -0.6 | -13.4 | 0.8 | 3.9 |
| half-0000-250m | -0.7 | -13.8 | 1.3 | 4.0 |
| moon-0000-250m | -19.7 | -19.0 | 1.6 | 1.1 |

The sea now meets a dark sky as it meets a moonlit one, with a line darker than the sky. **One rule fails:** `dark-2000-deck` has 0.0027 of the sea under the line black, 0.002 allowed.

## What is still seen

- **The village** from 160 m: its fire and lamps stand out more than before. People by the fire read as before.
- **The torch:** stones, chips and tufts within three metres can be made out; past it the ground is black, blacker than with no torch, for the eye gives way to a fire near it (`FireDim`, about 0.22 with one in the hand).
  That is at once, both ways: there is no slow getting used to the dark, so with the torch out the beach's line is back as it was, never brighter. The two multiply and do not fight.
- **The glow in broken water** is now the brightest thing on the sea; neither stranger called it too bright. Its strength was not changed.
- **The reef is the weak one.** Its broken water shows as blue glow along the shore, but neither stranger took it for surf, and both would have made for that shore. How it is heard was not tried here.

## Two strangers, told nothing (agents, not people)

Both: deep night in every picture; outlines, horizon and stars enough to choose a way by; nothing too bright; walk toward the palms, steer round the squall. Both: the deck too dark to work on, the unlit ground just enough to
walk on, the torch's pool useful looking down but small, and strange that a light makes the ground past it blacker. Faults they named that are there before too: hard edges on some glow patches, black dashes on the
ground, a dark band on the sea under the squall.

## For the builder with Unity

- `node tools/views/views.mjs` with `docs/research/experiments/1539-moonless-night/views.txt` and `-dark-nights`: deck 23.1, sail 24.8, beach 4.0, storm sea 19.8, from 250 m up 25.8, each within 2 (expect the last two lower,
  see above); the same at noon to the bit, and within 1 under a high full moon.
- The golden views `dock-night` and `night-north` move once it is on: take them again on the PC and the Mac, in a commit of their own.
- The nine lines of #1539 are out of `horizon-known.txt`. Until the switch is on those views fail as they did, so take the horizon set with it.
- On a build: a walk from the fire into the dark, a torch put out, a moonrise, and the reef by ear from 150 m.

## Taking the switch out

`DarkNights.Flag`, `Switched` and `Shown` (`Sky.cs` calls `Kept`); the row in `CommandLine.cs`; `SKY_STARS_HELD` from `Sky.shader`'s second keyword line, `SkyParts.hlsl`, `SkyParts.cs` and `CloudFeature.cs`, with `StarsHeld` in
`Sky.shader` always true; `CloudsNotFromPass`' line; in the bench `skymarch-held` and `--dark-nights`; two tests. That also takes back nine variants of the skybox. With the switch off nothing of it is compiled into the
shader drawn; the marching skybox has nine variants more to build.
