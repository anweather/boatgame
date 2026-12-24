# A ring of rock with one gap: still water while the storm goes by outside

Brief 440, 2026-12-24. The user, of the eight islands one knows from afar: "Seems like a new island type for these?" This is the first of them, "The Crown", made in earnest.
A kind of the island maker's own, from a seed. Behind `-ring-isles`, **off. Nothing here has been seen in Unity**: the shape, the rock, the wind, the swell and the tests are the game's own C#; the pictures are the sea bench's.

![From 8 km, 3 km and 1 km, before the gap, in its bend, the lagoon, the landing, the notch in the rim, looking back; by day and at evening; then the storm outside and within, and the wall of boats](sheet.jpg)

## What it is

The rim of a drowned crater, 1.8 km across, round a lagoon of 850 to 950 m.

| What a crew meets | How it is made |
|---|---|
| **A high side and a low side.** Teeth to 326 to 376 m on the four seeds tried, 204 to 259 m on the average; the far side about 100 to 113 | High toward where that world's storms come from (`GroundLayers.WeatherFrom`) |
| **From nearly everywhere it is shut** | One gap, 98 to 122 degrees round from the storm side; from one bearing it is a fold in the rock |
| **The gap:** about 20 m wide where it is narrowest, nearly three ships' beams, bent once | From no place at sea does one see the lagoon through it (tested on four seeds) |
| **A rock under the mouth's water**, 1.5 m down | In the usual swell it breaks at every seventh wave; in a calm it only shows dark; in a storm always |
| **Within: still water**, black sand, green slopes, a small hill in the middle, three thin falls | The teeth stand on their heads in it |
| **A dry floor under an overhang**, by the landing | At its back, the wall of boats |
| **A path to a notch in the low rim**, 58 to 64 m up | From it one sees both seas. A walker goes there from the landing, on four seeds |

![Another seed: from 3 km, on the gap's bearing, the lagoon at evening, from its notch](another-seed.jpg)

## Quiet, as rules

Plain C#, asked of the game's own storm (35 m/s), swell, raft and anchor.

| | Outside | In the bend | At the far berth |
|---|---|---|---|
| Swell in a great storm (`RingSwell`) | 2.7 m | 1.2 m | 0.02 m |
| Wind (`RingWind`) | 35 m/s | falling, one slam of a quarter more | 3.5 m/s |
| The sea's roar (`RingHeard`) | whole | gone within 7 s at a drift | a fourteenth, all of it low |

**The danger inside: claws.** In a gale, gusts fall down the inner wall on the side the wind comes from, strongest where the rim is high, and run out over the lagoon, some twenty an hour at any one berth. One sees each coming: the grass bends on the slope, then a dark front on the water, five seconds before it is felt. They never reach the far side.

| A raft at her stone, six minutes of the worst storm | Strongest wind | The stone went |
|---|---|---|
| On the far side, under the low rim: 8 m of water | 3.5 m/s | 0.0 m |
| Under the high wall: the bed falls away steep, over 20 m of water | 57 m/s | **64 m** |

The gust alone did not move her: in 8 m of water the game's stone held in 57 m/s of wind. It is the depth that does it, for her line is only 36 m. So I made the bed steep and deep under the high wall.

## Those who waited here before

`WaitedWall`: 26 old boats a seed, rafts, canoes and ships, no two alike, none over another, all in a hand's reach, most worn faint and four fresh; no word anywhere.
A crew that has lain in the lagoon through at least five minutes of gale, till it died down, may scratch its own: length, masts, sail set or not, how many aboard, how many patches. One for each storm, up to 24. It stays in the world's save (`waited`, which makes the save's version 46) and fades over the years.

## In the game now, and not yet

- **In the game, behind the switch:** the island with its rock, wood and far shape (looked for to 60 km); the wind and the claws, for sails and drift; the lagoon's mirror (`SeaWalls.hlsl`, under the keyword the cut island already has: nothing new to compile, nothing when off); the save's line.
- **Only as rules with tests:** the swell that dies (the game's own waves still run into the lagoon), the breaking rock, the claws' dark fronts and the bent grass, the falls, every sound, and **the hand that scratches**: nothing in play yet draws the wall or lets a hand touch it.
- **The game has no tide,** so the rock in the mouth goes by the waves alone.

## Raising it in Unity

`-ring-isles`: one a world, asked for at 34 to 62 km from home; the log says where (`RING world ...`). It stands beside `-spire-isles` and `-cut-isles` or alone. Every copy in a crew must be started alike.
Look at first: does the far shape give way without a jump; does the mirror fit the teeth over it; does a sail hang down past the bend; does one stand under the overhang.

## Cost

| | Seed 440 |
|---|---|
| The whole rock from far enough off to see all of it, at 4 m | 0.41 million triangles (the island cut in two: 0.47), 6.4 MB |
| Kept for near by, at 2 m | 26 MB; only what is close is drawn |
| From past the near view, one shape | 0.03 million triangles |

No frame has been measured, neither the mirror's nor any in Unity.

## Beside the real ones

| | Across | The rim | The way in | |
|---|---|---|---|---|
| Île Saint-Paul, Indian Ocean | [basin 1 km](https://www.wikiwand.com/en/articles/%C3%8Ele_Saint-Paul) | to 270 m | 100 m wide, a few metres deep | the nearest thing to ours in the world |
| Deception Island | [some 9 by 6 km, or 10 by 7](https://www.wikipedia.org/wiki/Port_Foster) | [542 m](https://www.wikipedia.org/wiki/Deception_Island) | Neptune's Bellows: 230 m by some, 500 to 560 by others; [Ravn Rock 2.5 m down in the middle](https://en.wikipedia.org/wiki/Ravn_Rock) | a whale catcher struck it in 1957 |
| Santorini | [7.5 by 11 km](https://volcano.si.edu/volcano.cfm?vn=212040) | no figure found | open | dark lava, red ash, pale pumice in bands |
| Port-Miou, a calanque | [1.4 km long](https://calanques-parcnational.fr/fr/calanque-de-port-miou) | | no width found | a shelter since antiquity |
| **Ours** | 0.9 km | 326 to 376 m | 20 m, bent | |

- **Like them:** the wind inside is the danger. the [Imray pilot](https://www.imray.com/media/dpsel0b1/ib0252-s.pdf) warns at Deception of violent winds that bounce off the mountains and of boats dragged to a lee shore; [a ship's log from Telefon Bay](https://www.barkeuropa.com/en/logbook/anchored-telefone-bay-deception-island) speaks of dragging in the gusts.
- **Unlike them:** real craters are rubble and scree far more than cliff, with slides that fan into the water; their skyline is broad and has few teeth. Ours is steeper, greener and more regular, and its gap a fifth as wide as the narrowest of theirs.
- The figures are search results' summaries, not read at their source; some disagree with one another. Of Lord Howe's lagoon I looked nothing up. No photograph was laid beside ours: the comparison is of words and numbers only.

## What strangers said

Three (AI readers, not people), shown eight pictures, told nothing, before the last mending (below).

| | All three |
|---|---|
| What is it? | From 8 km an island with two horns; from 1 km "split by a crack"; within, **a drowned volcano** |
| Did somebody build it? | No |
| Where would you go? | Through the crack, "the obvious door"; then the little island in the middle |
| What frightens? | The crack: swell, no room to turn. "Inside feels safe, almost too quiet" |
| Would you leave your course? | From 8 km perhaps; from the crack's bearing **yes** |
| The wall | Boats, drawn by sailors who sheltered here before. **Two of three, unasked: "I'd want to add ours"** |
| How high? | about 300 m, all three. **It is 365** |

They called fake: no surf at the walls, scraps in the air along the skyline (both mended since; they have not been asked again), a flat dark rock from 3 km, trees like umbrellas and green boxes, a far shore like a ruler's line, scratches too straight for a hand.

## What is weak

- **The sign of the gap is half there.** The white water at the walls is a stand-in in the pictures, laid where `RingSwell` says the swell comes whole; the game does not draw it. Spray over the rim is not made. The birds over the gap are true to size and hardly seen from 1 km.
- **The claws cannot be seen in any picture.** The rule says where the dark is; the sea is not told.
- The rock is the city mountain's painter with its even lines. The red ash bands come out pale rather than red.
- The falls are thin, and seen only from within.
- The lagoon's mirror is a sum of the rim's heights and not a picture of it: no trees, no hill and no raft in it but what the sea's own near mirror adds.
- The strangers' trees, birds, raft and people are the bench's stand-ins.

## Made again

`node tools/peak-bench/ring.mjs <folder> [--only a.half.day,b.3] [--part 0/3] [--size 1600x900]` (`ring.json`: seeds, lights, eyes); `dotnet run --project core/Experiments/CloudPeak -c Release -- ring <seed> <storms from>` prints an island's numbers, `ring-plan <file.pgm> <seed> <storms from>` draws it from above.
The numbers to turn are in `MadeIslands/RingIsles/`; how it hangs together: `unity/Assets/Boat/Scripts/MadeIslands/CLAUDE.md`.
