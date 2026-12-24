# Trails to a view, and the view gives away where to go next (D35, D36, #202, #232)

Behind `-trails-to-views`, off, and in `-all-new`. It needs `-near-isle` for the near isle, `-made-islands` with `-island-plants` for the others.
Compiled as Unity compiles it, **not seen in Unity**: the pictures are the kit bench's, from the game's own shapes and rules; its sea and woods stand in.

![before and after](pictures/before-after.jpg)
![the climb](pictures/the-climb.jpg)
![the view, morning, noon, dusk](pictures/the-view.jpg)
![two ordinary islands](pictures/ordinary.jpg)

## The climb, told

Written from the plan and the pictures; nobody has walked it.

We had sold the coconuts and there was light left, so we took the path with the rope up to the big bird. I thought that was the end of it. But behind her legs
the path goes on, between two white stones, and somebody has tied an orange rag to a stick. In under the palms you see ten steps ahead and no more. It turns
left, it turns back. On a trunk by the path somebody has cut days, forty-five, every seventh one red, and over them hangs the knot with three loops, the one from the beach
where I woke up. We stood there a while. Then a last bend, and an old plank on two stones, and it faces away from everything we know. Somebody cut down the
palms in front of it. We sat. And out on the reef, right in the gap, lies a raft with her mast still up and the same orange cloth flying. You can not see her from the village.
Nobody had said a word. My friend was already running down to the boat.

She is Maru's, who keeps the stall, wears that orange, and never says from where. In the broken hut lie a mat, a jar and a basket, and on her deck
stands a board with an arch and the sun in it: the Evening Door. Nothing in the game says any of this.

## Before: what was at the end of a trail

The 40 ordinary islands nearest home in each of five worlds (`dotnet run --project core/Islands -c Release -- trails 1 5 40`, 30 s).

| world | islands | a path begins at a landing | the planting's footpath | it climbs to a height | open sea from there | one of the island's own sights from there | a smudge on the horizon the water did not show | something new one would notice |
|---|---|---|---|---|---|---|---|---|
| 1 | 40 | 40 | 40 | 37 | 40 | 19 | 32 | 2 |
| 2 | 40 | 40 | 40 | 37 | 40 | 19 | 28 | 4 |
| 3 | 40 | 39 | 40 | 36 | 40 | 27 | 21 | 0 |
| 4 | 40 | 40 | 40 | 38 | 40 | 32 | 27 | 1 |
| 5 | 40 | 38 | 40 | 40 | 40 | 31 | 34 | 1 |
| all | 200 | 197 | 200 | 188 | 200 | 128 | 142 | 8 |

The brief expected "nothing", and that is right for what one would notice, not for what is there. Every island has a footpath up from a landing with `-island-plants`, and it ends with the sea in view. But **on 8 of 200 does one see
anything new that one would notice**. On 142 there is something new by the sums, 0.12 to 0.3 degrees tall: two to five dots, with nothing to point at them. Why it is always so: on this world's
curve a hill of 25 m sees an island's top hardly better than a boat does (0.1 degree more). So height alone gives nothing away here. What works is what the island itself **hides** from the way in.

The near isle's own hill path ended at the tern, which one has seen from 3 km out, and behind her stood a wall of palms.

## After

| world | islands | with a seat | a raft on a reef | an island behind | homes on another shore | a canoe on a shore | the nearest other seat gives away the same |
|---|---|---|---|---|---|---|---|
| 1 | 40 | 15 | 6 | 5 | 2 | 2 | 2 |
| 2 | 40 | 15 | 9 | 3 | 0 | 3 | 4 |
| 3 | 40 | 11 | 6 | 0 | 0 | 5 | 0 |
| 4 | 40 | 20 | 10 | 4 | 0 | 6 | 1 |
| 5 | 40 | 16 | 7 | 2 | 0 | 7 | 0 |
| all | 200 | 77 | 38 | 14 | 2 | 23 | 7 |

77 of 200, two in five. "Noticed" is at least 0.3 by 1.2 degrees in the eye, hidden from the landing and from the water at 60, 300, 900 and 2,000 m out, open from the seat, and seen from under
45% of the path. An island where nothing passes gets no seat.

**Never the same twice in a row holds for 70 of the 77.** For 7 the nearest other seat gives away the same kind: their neighbour in between has none. To close that, an island would have to work out its neighbours first,
about half a second each on the island maker's one worker. For the curator: is it worth it?

## What a view gives away (#232)

| | How far it carries | When | Weather | What is drawn |
|---|---|---|---|---|
| a raft on a reef, a flag at her mast | 110 to 520 m | by day; dark against the sky at dusk; not lit at night | not in fog | here |
| a canoe with her sail up, on a shore no path goes to | 80 to 300 m | the same | not in fog | here |
| an island behind this one | to 14 km here (40 km at most) | 6:00 to 19:30 | a third as far in rain, not in fog | the far islands |
| smoke, and lamps after dark | 4 km here | smoke 5:00 to 20:30, lamps 18:48 to 5:30 | no smoke in rain; lamps half as far | `-island-homes` |

By the sums smoke carries 16 km and lamps 14 (`Giveaways`), but the game draws a farm's smoke and lamps only within 4.4 km of its island. The rule keeps to what is drawn. Drawn farther, homes would be the
commonest goal instead of the rarest, and the only one that works at night. **That is the first thing I would do next.** The hours and the weather are data; nothing in play reads them yet.

## Where a trail goes

A rag on a stick between two stones at the landing's end; half way a cold fire ring, a standing stone or a drip cup; at the height, or up to 65 m farther where the brow is, a bench, a cairn, and stumps where trees stood in
the way. Only trees that stood in the way are gone. Whoever keeps by the seat three seconds has it drawn on the crew's chart ([picture](pictures/chart.jpg)): a mast, a smoke, or three strokes over an island.

## What strangers said

Two who were told nothing looked at full size pictures.

- **Would you go?** The near isle's raft 8 and 7 of 10; a raft in a bay 8; the canoe 5 ("small and plain, it could be my own boat"); at dusk 5, for nothing there is lit.
- **What now?** "Go straight to the beach to look at the boat. Someone has cleared the trees to make this view." One tied the rag, the knot's orange end and the raft's flag together unasked.
- **What do you expect?** Both: something in the broken hut, and who was aboard.
- **What is not done by the brief's own word (plastic, paper, foil):** stones ("putty", "bread rolls", "polystyrene"), palm trunks and the raft's logs ("plastic tubes"), bushes ("paper"), the bench ("a grey box"),
  the cuts in the trunk ("stuck on"; set flush since, not shown to a stranger again). Most are the village's own stones, bushes and wood in the bench's light, which has no bark or stone grain close by. **Judge them in Unity first**; if they are the same there, it is the kit's materials, not this trail.

## What it costs

- The near isle's village from its fire: 133,027 triangles all round, 133,015 before. On the trail 23,025 at the second bend, 19,258 at the seat (2,972 and 0 before). 1,343 palms, 1,344 before.
- An ordinary island's trail: 5,000 to 7,000 triangles near, 31 to 128 far off, 10 to 16 solids. Working one out: 19 ms, 37 at the most, on the worker. Where homes are asked for, a neighbour within 4 km may have to be planned first.
- Off: no object, no way, no piece, no look; the one sum is a switch read as an island is made.

## What to walk first in Unity

1. `Boat.exe -all-new -aboard -start-hour 11`, to the near isle: up the hill path, past the tern, sit. Is the raft whole in the gap, and hidden until the last bend? In the game's own palms the gap may be wider or narrower than here.
2. Look at the chart after three seconds: the mast with its flag behind the isle.
3. Swim or wade to her: does she lie on the reef and not over it, and can one stand on her deck?
4. World 3, the palm isle 8.8 km from home (island 537067504): follow the rag; a canoe's sail in the gap from the seat.
5. The same with two: the one who did not climb has the mark too.

## Not done

- With `-sit-together` (#1667) the bench is a seat, for it says so as the others do; the two have not been run together.
- Nothing aboard the raft or the canoe can be taken, and the canoe cannot be sailed. A stranger expects something there: a reason to have come. Coins, or a word from Maru, are the next step.
- D36's own sights (arches, falls, figures) are not drawn in the game, so no trail leads to one.

## Where the code is

`IslandMaker/TrailsToViews.cs` (the switch), `City/TrailPieces.cs` (what it is made of), `City/ViewTrail.cs` (one trail, laid), `City/NearVillage/NearIsleTrail.cs`; `MadeIslands/ViewTrails.cs` (the rule), `MadeIslands/Outlook.cs` (what is seen
over the sea, and the giveaways); `City/Game/TrailsInWorld.cs` (in play). Tests: `core/Tests.Integration.Islands/TrailsToViewsTests.cs`. The pictures again: `BENCH_TRAILS=1 node tools/kit-bench/scenes.mjs docs/design/studies/trails-to-views/views.json <folder>`.
