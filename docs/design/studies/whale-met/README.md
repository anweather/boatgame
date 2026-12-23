# A whale, half way across (#1502, `-whales`, off)

In the middle of a crossing, with no island in sight, a great whale may pass. Pictures: `sheet.jpg` (at 2 km and 500 m, both enlarged
3.2 times; 50 m; alongside; the eye, twice; under the raft; the tail). Films, with the sounds laid where the game would play them:
`1-the-spout-far-off.mp4`, `2-alongside.mp4`, `3-under-the-raft.mp4`, `4-the-tail.mp4`. All drawn without Unity by the sea bench
(`node tools/sea-bench/whale.mjs docs/design/studies/whale-met/views.json <folder>`): the game's own sea, whale and spout shaders; the raft
is a stand-in of boxes, and the terns and the fish that keep with her are not drawn there.

## How it goes

| Seconds of the round | What she does |
|---|---|
| the round before | she leaves her road and swims across to where the boat will be |
| 6, 33 | she breathes, each time nearer |
| 60 | she breathes beside the raft, about 5 m off its middle |
| 62 to 74 | she sinks a little, rolls, and her eye turns to whoever watches |
| 76 to 84 | she goes under the raft, her back 1.6 m below its logs; the raft lifts 7 cm |
| 87 | she breathes beyond it |
| 93 to 102 | her tail comes up, 5 m over the sea (the raft's mast is 3.4), and slides under |
| after | smooth water for a minute and a half; she is a minute down, and goes back to her road |

## Where, when and how often

Roads run between every two rows and columns of the islands' squares, bent to the widest water, so a crossing to a neighbour cuts one about
half way. On 20 seeds none comes within 600 m of an island's own waters, so where a whale goes there is no reef. A group swims 2 m/s, the
next a day's swim behind, so a place's whales pass at the same hour every day; seven places in ten are filled: a cow and calf, three
together, or an old one alone who sings.

A raft making 1.7 m/s straight to each of the three nearest islands, on 20 seeds (`WhalesTests.AFirstThreeCrossingsMeetOne` prints a row a seed):

| | Of 20 crews |
|---|---|
| a spout by day within 2 km, on the first crossing | 19 |
| the same, within three | 20 |
| a whale beside or under the raft by day, within three | 18 |

Of the 60 crossings, 59 had a spout and 33 a whale beside. If that is too many, `WhaleRoads.Held` (0.7) is the number.

**For the talk** (`WhaleSaid.Line`, true of each seed; nothing says it yet): "The great ones go by to the north, where it is dark blue.
Before the sun is high, every day. No reef where they swim." `docs/design/voices-of-the-peoples.md`, whose way the brief asks for, is on no
branch that was looked at; the line follows home's own (`docs/design/cities/home/says/`).

## What it costs

| | |
|---|---|
| Triangles, a whale | 8,512 within 130 m, 752 past it |
| Specks | 520 cards while a breath hangs (7 s), 1,700 while the tail sheds (14 s) |
| Draws | a whale 1, a breath 1, a tail's water 1; terns 1 and fish 1 for the nearest groups. Three whales breathing at once: up to 8 |
| Sums a frame, .NET on a busy cloud core | a pose 15 us, the water of three 10 to 40 us, a height under a hull 1 to 3 us, the tail's edge 170 us while it sheds |
| Looking for them, every 2 s, on a worker | 0.02 ms; the first time in new water 110 ms |
| The sea's shader | nothing but a test of one number where there are none; near one, up to 12 segments a whale a pixel. Not timed on a graphics card |

## What is false, or not known

- Far off the spout is drawn up to 4.5 times as tall as life (birds are drawn 1.7 times), and shaded grey where the sky behind it is white: against a
  pale horizon it is a grey tuft, not a white one.
- The tail's water falls as separate strokes; a real tail sheds a sheet first.
- Her flukes stand in a shallow V as they go down; a real whale's tips droop.
- The wash round her is one white ring, thickest close by; it does not trail behind her as foam does behind a boat.
- She casts no shadow on the sea bed or the raft.
- Nobody has heard the sounds. By number: the blow is loudest from its first tenth of a second and rings 3 s, its energy spread from under 150 Hz to 4 kHz;
  the hum has 88% of its energy under 150 Hz; at 2 km the blow comes 5.8 s late and 34 dB down, no duller than near.
