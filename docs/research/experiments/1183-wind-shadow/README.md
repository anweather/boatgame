# #1183: a tall island's wind shadow

**Verdict: only the pictures can tell, and they are ready to take.** Both halves are now in the game, behind
`-wind-shadow`, off by default and unchanged when off. Behind a tall island the wind falls to a third. The sails, the
pennant, the wind's lines, the smoke and the sounds feel it, because they all read `Sea.WindAt`. Since 2026-12-22 the
water shows it too: its ripples, its dark gust patches and its whitecaps follow the wind in the lee.

Home in play (the grown home, its high ground 314 m) throws a shadow 7.9 km long. The wind is at a third of itself
from 1.3 to 3.1 km downwind, and the shadow is about 1.7 km wide in a north wind. The forest island (150 m) throws
one 3.75 km long. Every high island and islet near home throws one too, 0.4 to 1.5 km long. The low atolls and cays
throw none.

At the shadow's edge, its gusts swing twice as hard as in open water, and the wind turns 20 degrees in toward the
lee. The question turns on whether a crew sees the lee coming. By geometry alone its smooth water is a thin band
under the horizon. From the raft's deck it first stands a pixel tall 0.69 km off (0.99 km on a 1440p screen), and
from the ship's wheel 1.8 km off (2.4 km). A raft at 4 m/s would have 3 to 4 minutes' warning, if the band reads.

Nobody has seen it drawn yet. The eight views to take are in `tools/views/sea/e1183-wind-shadow-views.txt`. Whether
the lee is then shelter, a trap, or both is for a crew at the helm to say.

## The question

Issue #1183, after GDC's "Blowing from the West: Simulating Wind in 'Ghost of Tsushima'". Would a tall island cast
a wind shadow? Downwind of its high ground the wind would fall away, it would be gusty and turning at the shadow's
edges, and the water there would be smooth. A crew would then learn to read the lee on the water, shelter in it, and
be caught by it rounding a headland.

Today the wind everyone feels is the weather's wind times its gusts (`Sea.WindAt`). The gusts are seeded waves that
know nothing of the land. The land and sea breezes blow round an island by the hour, but they take no notice of its
height or of which side is the lee. The swell already has a lee (B114), and the islands' wet and dry sides follow
the weather side (F61). The wind was the one thing that didn't.

## What was built

The brief asked for the change to be built behind a switch, so this experiment, unlike most, puts a file in the game.

- **`unity/Assets/Boat/Scripts/Sea/WindShadow.cs`** is plain C#, compiled in the core too (`core/World/World.csproj`).
  Each island is its middle, its length, its width and its way (from `IslandPlan.Extent`), and the height of its
  high ground (`Extent.peak`). For a place and the wind's way it gives three numbers:
  - **The share of the wind.** It is measured in heights of the high ground (`heights`) downwind of the island's
    middle. The share falls smoothly from whole at 0 heights to a third (`Lowest` 0.33) at 4 (`FullFrom`). It holds
    there to 10 heights (`EasesFrom`), and is whole again by 25 (`BackBy`).
  - **The width.** The shadow is as wide as the land across the wind. A long island is wider across a wind on its
    beam than along it (`HalfWidth`). Its edges are soft over 30% of that half-width on each side (`EdgeShare`).
  - **The edge.** The edge is 1 at the middle of the soft band and 0 deep in the shadow or outside it. There the
    gusts' swing is 2.5 times as big (`EdgeGusts` 1.5 added), still no more than the gusts' cap of 1.4 times the
    wind (`WindGusts.MostOfTheWind`, B327). The wind also turns up to 20 degrees in toward the lee's middle
    (`EdgeTurn`).
  - Of several islands, the place takes the least share and the strongest edge.
  - An island lower than 8 m (`LeastHeight`) throws none. Palms alone do not make a lee.
- **`Sea.cs`:** with `-wind-shadow`, `WindAt` is the shadow's own (asked through `PlaceWind`, below). The sea finds
  the four islands nearest the view whose shadow could reach it, up to 10 km off, every time it looks for the
  swell's bend, which is already a cheap, occasional look. Without the switch, `WindAt` is the same expression as
  before. With the switch and no island near, the wind is the same bit for bit (a test holds it).
- **The switch:** one row in `World/CommandLine.cs`, `-wind-shadow` (sea, off, #1183).
- **`core/Tests.Sea/WindShadowTests.cs`**, 7 tests:
  - the switch is off by default;
  - with no island near, the wind is bit for bit the wind times its gust;
  - straight downwind the share is a third at 4, 6 and 10 heights, and whole upwind and at 25 heights or more;
  - the wind is whole beside the shadow, gustier at its edges, capped, and turned in toward the lee (this test
    caught a wrong sign);
  - the width follows the wind across a long island;
  - a low island throws none;
  - the home island's shadow is found from its lee.
- **`core/Experiments/E1183/`** (run it with
  `dotnet run --project core/Experiments/E1183 -c Release -- <islands|line|map|edges|all> <folder>`, under a second)
  writes the numbers below: `islands.csv`, `line.csv`, `map.txt`, `edges.txt`.

The breezes and the calm sit under the shadow, not over it. The shadow scales `weather.Wind`, which already holds
the breeze, and takes its way from that wind. So a calm stays a calm, and the lee follows the wind as it is felt,
breeze and all.

### The water follows the wind at a place (2026-12-22)

The sea's shader drew one wind for the whole sea, so the lee's water still looked windy. Now one thing answers the
sails and draws the water, the **wind at a place** (`PlaceWind`). The calm discs of #1295 feed it as well.

- **`Sea/PlaceWind.cs`** (plain C#, in the core) keeps the lees and the calm discs near the view, four of each at
  most, as the very numbers the shader is handed. It answers `Sea.WindAt` from those same numbers.
- **`Sea/Shaders/PlaceWind.hlsl`** does the same sums in the sea's shader, at each pixel of water. The gusts, the
  wind, the small waves, the water's colour and the whitecaps follow from them. The whitecaps go by the wind to the
  power 3.41, so in the deep lee about 2% of the white is left.
- **`Sea/PlaceWindDrawn.cs`** hands the numbers to the shader once a frame, only with one of the two switches on.

What was checked, with no Unity Editor opened:

- **The same wind in both.** The shader file itself was run on this Mac's graphics chip at 960,000 places, across
  home's lee, the forest island's and a calm disc. The wind it draws is never more than 0.00003 m/s from the wind the
  sails feel. With one sign flipped on purpose it was 16.5 m/s out, so the check would have caught a mistake.
- **Unchanged when off.** With neither switch on, one test a pixel skips the new part of the sea's shader, and the rest
  compiles to the same instructions as before, one for one.
- **It compiles.** The whole sea shader compiles with the newer of the two compilers Unity ships (DXC). The Editor uses
  the older one (FXC) unless told otherwise, and that one can't be run alone, so its first word waits for the Editor.
  Every script of the game compiles against the Editor's own libraries, as a build and as the Editor would, with the
  game's analyzers on.
- **Tests:** `core/Tests.Sea/PlaceWindTests.cs` (10), and two in `core/Tests.Measure/ViewListTests.cs` that hold the
  views as far from the edge as their names say.

## What was measured

### The islands (seed 1)

| island | high ground | half-width across a north wind | wind at a third | gone at |
|---|---|---|---|---|
| home in play (grown) | 314 m | 850 m | 1.26 to 3.14 km downwind | 7.86 km |
| home as it was (`-home-today`) | 27 m | 136 m | 108 to 270 m | 675 m |
| the forest island | 150 m | 299 m | 0.6 to 1.5 km | 3.75 km |

In the 30 km round home there are 57 islands:
- all 19 high islands throw a shadow, 0.4 to 1.55 km long (889 m in the middle);
- all 3 islets throw one, 0.65 to 1.0 km long;
- the tall forest island throws one 3.75 km long;
- none of the 20 atolls or 14 cays throws one.

So the shadow is a home-waters thing: the home island, the forest island, and a few hundred metres behind each
high island.

### Downwind and across

Straight downwind of the high ground (the same in heights for every island):

| heights downwind | 0 | 2 | 4 | 6 | 10 | 15 | 20 | 25 |
|---|---|---|---|---|---|---|---|---|
| share of the wind | 1 | 0.67 | 0.33 | 0.33 | 0.33 | 0.5 | 0.83 | 1 |

Across it at 7 heights: a third out to half the half-width, then 0.38 at 0.8 of it, 0.67 at the edge (gusts at
their strongest, turned 20 degrees in), 0.95 at 1.2 and whole at 1.5. In a strong wind (level 3, 13 m/s) the deep
lee blows 4.3 m/s, a light wind. In a gale (level 4, 20 m/s) it blows 6.6 m/s, a fresh wind. The map of home's
shadow (`map.txt`, the wind blowing down the page):

```
  1002 m |                   !!!+++++++++++++++++!!!                   |
  1326 m |                   !!!@@@@@@@@@@@@@@@@@!!!                   |
   ...       (the same to 3.6 km)
  3918 m |                   !!!+@@@@@@@@@@@@@@@+!!!                   |
  4566 m |                   !!!:+++++++++++++++:!!!                   |
  5215 m |                   .!.:::::::::::::::::.!.                   |
  5863 m |                    .....................                    |
  6835 m |                                                             |
```

### How fast it comes on, and the edges

The edge's sharpness decides whether a crew is warned or caught: the time a boat takes to go from 90% of the wind
to half of it, sailing at 4 m/s.

| island | across the edge (7 heights down) | down the middle from the island |
|---|---|---|
| home in play | 218 m, 55 s | 537 m, 134 s |
| the forest island | 77 m, 19 s | 256 m, 64 s |
| home as it was | 35 m, 9 s | 46 m, 12 s |

At the edges the gusts swing harder, from lull to gust (5% to 95% of places):
- in everyday weather (gustiness 0.15), 35% of the wind in open water and 77% at the edge, the strongest gust 1.21
  times the wind in open water and 1.40 at the edge;
- in a squall (0.4), 66% and 105%, both capped at 1.40.

So entering the lee across its edge at the forest island takes about 20 s, through a band of hard gusts and a
20-degree header or lift. Sailing into it from behind the island takes a minute or two.

### What could not be measured here

The boat in the lee. I sailed the raft and the village canoe through the lee in the core (`QuickRun.SeaBoat`, its
steering, its sheet trimmed to `BestSheet` and never eased), but the runs can't be trusted:
- across the lee, the canoe turned back at the forest island's shadow edge;
- held steady at each share of the wind, both boats capsized in most runs. The canoe capsized even at a third of a
  strong wind (4.3 m/s), with the sheet hauled to its best and nobody easing it or sitting out.

So no boat speeds are claimed. How a boat fares in the lee needs a crew that eases the sheet, which means play.

## What waits for Unity and for players

1. **The pictures (the point of the question).** Take the eight views twice and set the two takes side by side:

   ```
   node tools/views/views.mjs tools/views/sea/e1183-wind-shadow-views.txt <folder>/off
   node tools/views/views.mjs tools/views/sea/e1183-wind-shadow-views.txt <folder>/on --game -wind-shadow
   node tools/views/views.mjs compare <folder>/off <folder>/on
   ```

   They look across home's lee where it is deepest, its near edge 0.5, 1 and 2 km off, from the raft's deck and from
   the ship's wheel, once under a grey sky, and once from 480 m up with the whole lee in sight. A player at 1440p sees
   twice the pixels in the table, so take them once with `--game -views-saved --game 2560x1440` too.

   | the lee's near edge | 0.5 km off | 1 km | 2 km |
   |---|---|---|---|
   | its band from the raft's deck, 1280x720 | 1.6 px | 0.5 px | 0 px |
   | from the ship's wheel | 6.8 px | 2.6 px | 0.8 px |

   The raft's views are in a fresh wind (level 2) and the ship's in a strong one (3). In a strong wind the crests
   within 300 m of the raft hide most of that thin band at a middling moment (worked out from the core's waves), so from
   her deck expect the lee to show in a fresh wind, and only now and then in a strong one.

   Does the lee read as a paler, smoother band with no whitecaps in it? From how far, on each boat? From above, does
   it start at the island and run downwind, with no hard line at its edges?
2. **The play the issue asks for.** In a wind of level 3 to 4, sail past the home island and the forest island
   downwind of their ridges. Can the crew see the lee coming, and do they use it (to rest, to anchor, to dodge a
   gust) or get caught in it? The numbers above say the forest island's edge comes on in about 20 s, and home's in
   about a minute.
3. **The wind's lines and the pennant** already follow `Sea.WindAt`, so they fall slack and swing at the edges with
   the switch on. Look whether the turn at the edge is too much or too little.
4. **Not modelled:**
   - the shadow is measured from the island's middle, not its highest point (the grown home's high ground is at its
     west end), and uses its highest point's height for its whole width;
   - there is no wind speeding up round the island's ends (the corner effect), and no eddy turning the wind back in
     the near lee;
   - the waves are not sheltered. The lee's water loses its ripples, its gust patches and its white, but the wind's
     waves run on at their full height, and one can still break over a boat there;
   - the grass and the trees on shore sway to the open wind, even in the lee;
   - the pennant of a boat more than 250 m from the view shows the open wind (`BoatRig.WindAt`). Its sail feels the lee.

## If it is taken

Grooming would make one task: a play with the switch on to tune `Lowest`, `FullFrom`, `BackBy` and the edge. With
that, the lee goes in the glossary as built and the switch comes out.
