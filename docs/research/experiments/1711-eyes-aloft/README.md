# #1711: the ship wants two pairs of eyes in a strange bay

**Built. At noon a friend aloft and the oars at the wheel bring the ships that strike a strange reef from 152 in 200 down to 34.**
The crow's nest looks over every sail, the wheel sees under them, the wheel can back the oars, and a call from aloft is heard in a gale.
All of it is sums and the bench's pictures: nobody has sailed it in Unity.

![the wheel and the nest, full sail, before and after](eyes.jpg)

## A bay entered, told by the two

The near isle at noon, 8 knots under half sail, steering north (`E1711 story`; the ship's own numbers, the words ours).

> **Aloft:** I had it a hundred metres off, a pale bar right across, and dark water to the right of it. I called "reef ahead, go right".
>
> **At the wheel:** I saw blue water and an island. I'd have seen the bar at sixty metres, and she needs seventy-five. I pulled back until the sails were in, kept pulling, and
> put her right: the oars on the left dug in, the ones on the right backed. She came round with twelve metres under her.

Alone at the wheel, on the same line, she strikes.

## What each eye sees

Percent of the water within 25 m either side of her course, 60 and 100 m ahead of her stem, by rays at every triangle of her as she is drawn, her sails full:

| | sails in | half sail | full sail | full, yards braced |
|---|---|---|---|---|
| wheel, before | 41, 57 | 41, 57 | 41, 46 | 41, 37 |
| **wheel, now** | 44, 57 | 44, 57 | **44, 57** | **44, 57** |
| nest, before | 85, 76 | **0, 0** | **0, 0** | **0, 0** |
| **nest, now** | 93, 100 | 93, 100 | **93, 100** | **93, 100** |
| bow, before and now | 70, 81 | 70, 81 | 70, 81 | 70, 81 |

- The asked half at 100 m from the wheel and three quarters from the nest are met. At 60 m the wheel has 44%: that is her own bow and rails, not her sails.
- At 150 m under full sail the wheel had nothing and has 61%.
- #1696 said 0 from the wheel under full sail: it drew the sails as flat boards. The real cloth fills and lifts, so there was a slit under it already, and it shut as she pitched or the wind fell. Now the foot stays over the eye even slack.
- With her old plain look (`-not ship-made`) the wheel has 46% at 100 m, just short; its bow rails have more posts.

## What was changed

- **The nest** is on the main mast over the topsail's yard, 18.3 m over the deck (11 before), reached by the same two rope ladders run on: about 25 s to climb, 14 before. The mast is no taller. Stays, backstays and lifts are made fast under it.
- **The three lower sails** have their foot drawn up in the middle, corners where they were (the main's 0.4 m higher). Her speeds are as they were: the sums still push by the plan's own box of sail, which is a little more cloth than is drawn.
- **Her outline:** at a kilometre she has a small basket at her main masthead, and three arches of light under her sails. The bulge the main topsail made round the old nest is gone. From the deck there is more sky and sea ahead.
- **The masts stay in one line.** Standing 0.6 m aside brings the wheel from 57% to 48% at 100 m, 0.9 m to 39%: in line they hide each other.
- **`SailSeeThrough` is left as it is.** It thins at most 2% of any of the ship's cloth from the wheel and none from the nest. The raft and the canoe still need it.
- **The oars from the wheel:** sails in and S held on, every oar backs; with A or D, one side against the other; let go, they rest. No new button. The canoe's crew do it too, the raft has none.
  From 8 knots, sails in, in the core: she stops in **35 m**; turning, her stem goes on **38 m**, 75 by the rudder alone.
- **The call:** over the nest's 20.5 m a voice reaches the wheel at -25.1 dB, and a gale is about -23.3, so it was lost. Between the nest and the open decks a voice is now 4 dB louder (-21.1): heard in a gale, lost in a great storm (-19.5).
  The gale's figure is worked out from the fair day's and the gale's wind measured apart, not heard aboard.

![outline, deck and a kilometre, before and after](looks.jpg)

## Twenty crews, ten bays

Ways in that end on the reef, of 200 (20 crews into each of the ten nearest islands with a reef, half sail, 5, 8 or 11 knots; `E1711 bays`):

| | 7, clear | 9, 12, 15, clear | 17, clear | grey |
|---|---|---|---|---|
| nobody aloft, the wheel | 190 | 152 | 190 | 187 |
| nobody aloft, the wheel and the oars | 163 | 84 | 164 | 157 |
| one aloft who calls, the wheel | 171 | 54 | 171 | 160 |
| **one aloft who calls, the wheel and the oars** | **119** | **34** | **120** | **100** |

- **Each half helps, and both together most.** Come in with the sun high.
- By a low sun and a grey sky half still strike even with both. That is what the lead line, or waiting for noon, is for.
- One bay, a huge cloud jungle isle, takes 106 of 120 whatever is done: its reef bends round the way in.

**How:** the ship's turns are the game's own ship on its own sea, her path laid over each island's own depths; struck is any of ten points of her keel over less water than she draws.
Only ways in with a reef more than 40 m before the land are counted, so these are the bad ones, not all of them. How far each eye reads a reef is #1696's
(noon 100 m aloft and 60 at the wheel; low sun behind or grey 60 and 40; low sun ahead 40 and 20), a fifth more or less by the crew, 3 s to call and 1 to act.

**Can't tell:** the nest is 7 m higher than the one those distances were read from, so aloft may see farther than is counted here. One seed. A crew that sees the reef always turns to the side with less of it in sight. Nobody slows down beforehand.

## For the builder with Unity, first

`docs/work/in-play-list.md`, "Two pairs of eyes in a strange bay". The likeliest faults: something of the rigging through the climber on the longer ladder, the main mast's pennant hanging into the nest in a calm, and the painted
sails (the crew's bird on the fore course is a little flattened by the drawn-up foot).

**Again:** `dotnet run -c Release --project core/Experiments/E1711 -- seen` (or `bays`, `story`, `thinned`, `by made wheel 100 1`);
`node tools/kit-bench/scenes.mjs docs/research/experiments/1711-eyes-aloft/views.json <folder>`.
