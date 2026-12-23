# #1142: a storm's wind running out ahead of its rain

**The question:** would a storm's wind running out ahead of its rain (a dark ruffled line coming across the water, the
wind turning to blow out from the storm and rising to its gale a minute or two before the rain) give a crew the moment to
drop sail that sailors get from a real squall?

**Verdict: take it, with the front about 600 m ahead of the rain, not 1 to 2 km.** It only helps the half of the storms
that come across the water, though: the other half grow up right over the boat, and there the front gives no warning.

- **Today there is no warning in the wind.** The storm's wind is half risen just as the rain starts (0 s apart, at most
  4 s), and it keeps the weather's direction.
- **With the front, from the raft's deck:** the line is seen a median 1.8 to 2.9 minutes before its wind, and the wind
  comes 1.6 to 2.3 minutes before the rain. So line to rain is 3.4 to 5.2 minutes, inside the videos' one to ten.
- **The wind's turn is plain:** a median 83 degrees for a light storm, 41 for a middling one and 56 for a great one.
- **It makes dropping sail matter.** In a great storm's front the raft's mast breaks every time with the sail left
  up, a median 17 s after the wind starts to rise. Sail down within 10 s saves it every time; begun at 20 s, 8 of 9 are
  lost. The ship
  loses a mast in 5 of 9 with her sails up and none if they start down within 10 s. Today a crew that waits 30 s still
  saves every mast.
- **1 to 2 km is too far at our storms' speeds.** They drift 4 to 6 m/s, so 1 to 2 km is 3 to 8 minutes of gale before
  the rain, not a minute or two. It also blows on many who never get rain: 19% of fronts at 1 km and 48% at 2 km, against
  10% at 600 m.

## What was built

`core/Experiments/E1142/` (run: `dotnet run -c Release --project core/Experiments/E1142 --
docs/research/experiments/1142-gust-front [passes raft ship views]`; the passes and the views take about a minute each, the
boats about ten). It only reads the core.

- **`GustFrontTrial.cs`: the front,** a pure function of the storm's disc, its way and the place. Its edge stands a set
  lead ahead of the rain on the side the storm drifts to and closes to the rain behind. Inside it the wind rises over
  100 m to the storm's own strength (`StormWind`), blows out from the storm, and eases to half at the storm's back.
- **`Passes.cs`:** every storm that rained on 16 places over the open sea (seeds 1 and 2, 10 hours of play each, 171
  storms), timed at the place with the front 300 to 2000 m ahead. Only 14 of them were great.
- **`BoatsTrial.cs`:** the core's raft and ship under full sail in a fresh wind, on three courses, met by today's storm wind
  (rising over 63 to 94 s) or the front's (17 to 25 s, turned 90 degrees either way or not at all). The sails stay up, or
  come down at the game's own speed (about 3 s) from a set moment.
- **`SeaView.cs`:** the line drawn on the core's sea from the deck and the wheel. It is not the game's sea shader.

## What was measured

**The storms that came across** (`passes.md` has every lead), the front 600 m ahead; seconds, the median and the tenth to
ninetieth of a hundred:

| storm | how many | the wind before the rain | the line before the wind, raft | ship's wheel | line to rain, raft |
|---|---|---|---|---|---|
| light | 56 | 96 (84 to 132) | 108 (32 to 128) | 156 (32 to 232) | 204 (120 to 256) |
| middling | 22 | 104 (92 to 168) | 124 (0 to 140) | 128 (0 to 304) | 228 (96 to 268) |
| great | 6 | 140 (136 to 196) | 172 (164 to 220) | 364 (256 to 392) | 312 (300 to 416) |

**The other half:** 87 of the 171 storms (51%) came to strength with the place already under them. There the front and the
rain start together, with no line to see.

**What it costs the peace:** a storm's wind blows 7.7% of the time with the front at 600 m, against 7.4% today, 8.6% at
1 km and 12.4% at 2 km. At 600 m it reaches the home waters' edge 0.11% of the time, where storms are meant never to come.

**Sails left up, and let down** (`raft.md`, `ship.md`): masts broken within a
minute. The raft never went over; the ship was once laid past 75 degrees by the great front, sails up.

| boat, storm | today, left up | the front, left up | first break | front: down from the first rise | 10 s after | 20 s | 30 s |
|---|---|---|---|---|---|---|---|
| raft, light | 0 of 3 | 0 of 9 | | | | | |
| raft, middling | 2 of 3 | 4 of 9 | 32 s | 0 | 0 | 0 | 1 |
| raft, great | 3 of 3 | 9 of 9 | 17 s | 0 | 0 | 8 | 9 |
| ship, light or middling | 0 of 6 | 0 of 18 | | | | | |
| ship, great | 0 of 3 | 5 of 9 | 29 s | 0 | 0 | 3 | 4 |

**How far off the line shows** (one pixel tall at 1280x720; `views.md` from the drawn pictures agrees): 570 m from the
raft's deck and 1.3 km from the ship's wheel. It is a thin line: one row of pixels at 700 m, two at 400 m and four at
200 m from the raft, darkening the sea by 9 to 19%.

![the line 200 m off, from the raft](raft-200m.png)

The insets are the box round the horizon, six times: with the front above, today below.

## What this leaves out

- The sea the boats sailed keeps its fresh-wind waves; a great storm's own sea was not raised.
- Whether a one-row line catches a player's eye, among waves, spray and haze. That is the game's to show.
- The play itself: a crew must see it, agree, and reach the sail. The numbers say they have about two minutes on the raft.

## The real task, and what a builder with Unity must do

M, as the issue says.

1. The front in the plain weather (`Storms`, `WeatherHere.Felt`): its strength and its turn, read by the sea, the boats,
   the sound and the sea's memory alike. Kept off the home waters by adding its lead to `HomeClear`.
2. The line on the water: the first trip's `Squall` band draws one straight, finite stripe. It needs the storm's curved
   edge, for the nearest storm or two, and the whole band back to the rain ruffled.
3. A sky bench view and the first look: can the line be picked out at 600 m from the raft, and is it too thin?
4. Then the play: two people on the raft, told nothing, with a middling and a great storm coming.
5. **For the curator:** the storms that grow overhead. Either let the front run out while the storm is still building (its
   towers give that sign today), or have storms reach strength before they reach a boat. Without that, half of all storms
   still arrive unannounced by the wind.
