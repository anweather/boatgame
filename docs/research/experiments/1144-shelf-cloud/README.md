# #1144: a low shelf cloud along a storm's front edge

**The question:** would a low dark shelf cloud along a storm's leading edge, seen from 5 to 10 km, tell a crew which way
the storm is coming and that its wind is close, before its line reaches the water?

**Verdict: needs Unity to tell.** The shape works, and it says the one thing today's storm can't. But at 10 km it
promises a wind that almost never arrives, so as storms are now it is a sign for 5 km and nearer.

- **Which way: yes.** A reader told nothing, given only the drawn picture, never once picks out a storm coming straight
  at the boat today. With the shelf it catches 4 to 6 of the 6 such ways, at every size and distance but one, with at most
  1 false alarm in 18.
- **Which side it passes: today's towers mostly say that already.** The towers lean the way the clouds drift, and
  storms drift within 25 degrees of that. Read by the lean, today's storm names the right side as often as with the
  shelf, except for the smallest storm at 10 km and any storm within 2 km. The issue's "the towers alone don't" is only
  true of coming against going.
- **Its wind is close: not from 10 km.** At full strength a storm drifts only about its own width, then dies. Of the
  times a storm was heading straight at a boat, its rain got there:

| storm | 10 km off | 5 km off | 2 km off |
|---|---|---|---|
| middling | 0% | 11% | 66% |
| great | 4% | 49% | 79% |

## What was built

`core/Experiments/E1144/` (run: `dotnet run -c Release --project core/Experiments/E1144 --
docs/research/experiments/1144-shelf-cloud`, about two minutes). It only reads the core.

- **`ShelfTrial.cs`: the shelf,** a pure function of the storm's place, way and size. It is a wedge under the storm's
  base on the side it drifts to. Its underside is 500 m up, its lip is 1 km ahead of the rain (the gust front's edge,
  #1142), and its top slopes from the storm's base down to 800 m at the lip. It is whole from size 0.45 and gone below
  0.3, so light storms get none.
- **A plain stand-in for the storm** round it: the game's radius, base (1500 m), deck and top, with the game's lean
  (2.5 km downwind by the top of the sky). It is not the game's cloud: no sky shader runs here.
- **`Reader.cs`: a reader told nothing of the track.** It finds the rain, then looks below the storm's base for cloud
  standing out past it. On one side: moving that way. On both, dark across the front: coming. Failing that it reads the
  tower's lean.
- **The seed's own storms** (seeds 1 to 3, 20 hours of play each) for how many arrive.

## What was measured

**The reader** (`reads.md` has every size): a storm of size 0.55, over 24 ways it can be moving.

| rain's edge off | today, coming caught | today, right side by the lean | shelf, coming caught | false alarms | right side |
|---|---|---|---|---|---|
| 10 km | 0 of 6 | 20 of 20 | 4 of 6 | 0 of 18 | 18 of 20 |
| 5 km | 0 of 6 | 19 of 20 | 6 of 6 | 0 of 18 | 16 of 20 |
| 2 km | 0 of 6 | 10 of 20 | 6 of 6 | 0 of 18 | 16 of 20 |

A great storm at 2 km fills the whole 60 degree view, so the reader has no edge to look past and says nothing either
way. A crew would turn their head.

**How large it is** (`views.md`; size 0.55, from the raft's deck, degrees above the horizon):

| rain's edge off | underside | top at the lip | today's base there | pixels its own pass would touch |
|---|---|---|---|---|
| 10 km | 3.2 | 5.1 | 8.5 | 4% |
| 5 km | 7.1 | 11.3 | 16.7 | 16% |
| 2 km | 26.5 | 38.6 | 36.8 | 50% |

It stays an arc on one storm with lit sky under it, so in these pictures it doesn't read as a second cloud layer. They
hold one storm and no other cloud, so that is not settled.

**`sheet-middling.png`** and **`sheet-great.png`:** today, then the shelf coming, crossing and going, at 10, 5 and 2 km.

![a middling storm](sheet-middling.png)

## What this leaves out

- The reader and the pictures were made by the same hand. The issue's own test, a person told nothing looking at the game,
  has not been done, nor has the comparison with photographs.
- The game's haze, storm light and ragged cloud could hide the shelf, above all at 10 km.

## What it would cost, and what a builder with Unity must do

M, as the issue says, with one thing it doesn't mention: **the shelf hangs below the clouds' floor.** The cloud march
starts at `_CloudBase` (1500 m), so nothing at 500 to 1500 m can be drawn by it.

1. Give the nearest few storms of size 0.3 and up to the shader (place, way, radius, strength) and march the shelf only
   where a ray crosses its shell: about 20 to 25 samples on the pixels in the table. If #1141's 600 m base is taken,
   most of the wedge falls inside the layer and only its lowest 100 m hang under it.
2. Draw it in a sky bench view at 10, 5 and 2 km, coming, crossing and going, beside photographs of shelf clouds at sea.
   Show those to someone told nothing. Measure the frame at 2 km, where half the view is shelf.
3. Take #1142's front first, or together: the shelf rides on it and is a false sign without its wind.
4. The curator's: how far storms travel at full strength. Until they go farther than their own width, draw the shelf in
   over the last 5 km, or accept that most shelves seen never arrive.
