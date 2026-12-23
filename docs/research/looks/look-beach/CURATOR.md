# The beach, from knee-deep water to the first palms (`-beach`)

Drawn without Unity by the sea bench on three of the game's own beaches: home's (gold), the wreck's cay (white coral) and the forest
island's cove (black). Views `tools/sea-bench/beach-views.txt`; `node tools/sea-bench/beach-views.mjs <folder>` draws them again.

**See first:** [the wash on the cay](see-1-the-wash.jpg), [walking home's beach at a low sun](see-2-a-low-sun.jpg),
[knee-deep, the bottom coming up](see-3-knee-deep.jpg); each before on the left. Then every view: [noon](noon.jpg), [low sun](low.jpg),
[overcast](overcast.jpg), [moon](moon.jpg), and [a wind](wind.jpg).

## The photographs gone by

Looked at, never copied here; all on Wikimedia Commons:

| For | File |
|---|---|
| the wash's edge, its lace, wet beside dry sand | `Swash Lano Beach Samoa.JPG` |
| the line of weed and the lesser ones below it | `Wrack line reveals last high tide mark near the dunes.jpg` |
| black sand: one thin pale line, the shine at the water | `Punaluu Black Sand Beach, Hawaii, USA8.jpg` |
| ripples and nets of light through shallow water | `Shallow water ripples, Praia de São João, Costa da Caparica, Portugal julesvernex2.jpg` |
| a crab's hole and its balls of sand | `Crab sand balls, Koh Yao Noi, Phang Nga Bay, Thailand.jpg` |
| the water's colour over pale sand | `Maafushi-Beach-Maldives.jpg` |

Six, because the server asked for fewer requests. None of a coral head, sea grass, a pool behind a bar, or a beach by moonlight: those are
from knowledge, not from a photograph.

## The rounds, and what was wrong in each

1. A weed line, swash marks, ripples, sea grass. Wrong: hardly a wet band; the nets stretched with depth; the wash one white sheet.
2. The water cleared, foam torn into cells. Wrong: straight spikes, not lace.
3. Round holes in the foam, prints darkened, each island its sand. Wrong: coral sand burnt out; foam dotted like a leopard; the relief soft.
4. Sharper dimples, a damp band. Wrong: in a wind the stirred water showed bare bottom.
5. Milky water in a wind, the sun at 16:48. Wrong: the wet film on black sand mirrored plain grey; the weed meshes lay like planks.
6. The film takes the horizon's colour, the weed meshes left out. Wrong: the thin sheet neon, its edge a bare polygon.
7. **The bench's own fault found:** it gave the sea 1/w for w, so a metre of water counted as several. Mended, both the game's sea today and
   this one look much better, and every "before" was drawn again. Wrong: a line where the sand passes under the still water.
8. The line gone. Wrong: swash marks like embossed rope; only a rim of foam at the wash's edge.
9. Thin, broken marks; lace behind the edge. The last.

## What it costs

`node tools/sea-bench/reads.mjs` on the compiled shaders, every branch counted once:

| | Texture reads before, after | Sums before, after |
|---|---|---|
| the ground and its sand | 27, 27 | 6,701, 13,142 |
| the soft sand round a player | 32, 32 | 6,723, 13,172 |
| the sea | 121, 122 | 8,302, 9,595 |

The sea's one is in a branch that takes the place of another read, so no pixel reads more. The sums are the cost: most are noise, in branches by
height, so a pixel of sand runs only some of them (how many was not counted); none run over 6 m up, on grass, or in open sea. Milliseconds: only a build can say.

**Off, not a pixel changes:** five views (walking, knee-deep, from above, the cove, the wash) at noon and by moonlight drawn with the
shaders of the development line and with these, the switch off: no difference in any pixel. In Unity it is still to be shown.
