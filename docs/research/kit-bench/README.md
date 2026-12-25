# Buildings pictured without Unity: yes, for shape, proportions, colours and variety; part for a village wall's stones

The question: can a person judge one of the kit's buildings from a picture made with no Unity, so many workers draw and
judge them side by side? The tool and how to run it: `tools/kit-bench/README.md`.

| Picture | What it is |
|---|---|
| `coastal-tower-unity-ours-over.jpg` | the bone city's coastal tower: Unity's kept picture (`docs/design/studies/C87/mawas-coastal-tower-before-after.jpg`, its right half), ours from the same spot, and ours half laid over it |
| `bone-rib-house.jpg` | the rib house: street, right, back, left, the corner from a person's eyes, four variations |
| `coastal-village-house.jpg` | a coastal village's house the same way, its thatch as laid |

## Held against Unity

The one building found among the kept pictures that was taken by Unity, stands alone and is a kit recipe is Mawas's west
coastal tower; the other sheets of single buildings in `docs/design/studies/` are the core's own drawings. No picture of
the city's workbench is kept, so the bench's own light has not been held against Unity's.

- **The same:** the outline, the platform, the crown's jaws, the lamp, the stakes and the ladder lie on Unity's. The shade
  under the bones is as dark (76 to 83 of 255 against Unity's 75 to 80).
- **Different:** the joints between the drum's bones are half a bone aside. A tower of one course fewer lays them right,
  so the picture's tower was most likely laid from another seed (a tower's seed is its place in the city's plan); that was
  not proved. Its foot stands about 1 m deeper in the hillside than the bench's flat pad (`--sunk 1`). The lit bone is
  brighter in ours (166 to 173 of 255 against 132 to 154) and a little warmer (red 1.14 times blue against 1.08 to 1.11):
  the sun and sky were set by hand to that cloudy day, so this says how near the guess was, not that the shader differs,
  and absolute brightness is not proved. There is no sea, sky, wall or grass.

## What it can judge

A kind's shape, its proportions beside a 1.8 m figure, its looks' colours beside each other in sun and shade, the kit's
own patterns (the plait, limewash's streaks and flakes, the thatch's courses), its doors, and how far its variations differ.

## What it cannot

- **The stones on a village's rubble walls**, plinths and door steps: Unity lays them as separate stones
  (`CottageDress`, `TestGroundScattered`), so the walls here are plain. The same for a turf roof's tufts, yard things and
  what stands inside a lived-in house.
- **The building in its place:** the ground's stain at its foot, the slope, its neighbours, the game's sky and hour.
- **Rooms lit by their hearth and lamps;** inside, only the shade each face carries is drawn.
- The sail's own shader (drawn as the kit's cloth), the thatch's stir and its plants' shader (drawn by the kit's), glow
  round bright things, how it looks far off and the frame rate.
- Most city looks are one flat colour here **because they are in the game**: `KitDrawn` gives a skin texture coordinates
  only for the plait and the missing look, so a plank's or bark's painting never shows on them.

## The seconds

On 4 cores: 11 s for a kind's six pictures at 1280x720 (1.8 s each), the same bytes each time; one picture alone 2 to 3 s;
37 s the first time on a new machine or after the game's C# changed. Four workers at once on those 4 cores took 26 to 29 s
each.
