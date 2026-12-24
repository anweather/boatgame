---
name: make-a-place
description: Make a new place for the game (a city's quarter, a town, a village, a landing, a cave, a ship's inside) look wonderful fast. One small whole piece on one shaped ground, drawn without Unity in seconds, seen from where a player stands, judged by its own maker and taken again five or six times, big shapes first. Use whenever a place is made or remade, or when a brief for one is written; brief.md beside this file is the brief to copy. The user, 2026-12-22, on the mushroom town: "What did we do differently here? We need to figure out what made this so good so fast so we can write it down and repeat it."
---

# Make a place

## Where it comes from

On the evening of 2026-12-22 two workers were given the same brief at the same minute, one for the town in the caps, one for the
stilt city. Neither knew of the other. Both came out as the best places in the game so far.

| | ground, plan and every kind standing | done | rounds of pictures | buildings |
|---|---|---|---|---|
| the town in the caps (`feature/quarter-cap`) | minute 29 | minute 52 | 5 | 43 |
| the stilt city (`feature/quarter-stilt`) | minute 23 | minute 61 | 6 | 41 |

Four more came the same evening by the same brief with the rooms and the town in it from the start: the lashed ships, the giant's back, the bird
cliffs and the home village, each first pictured within the hour and finished, rooms and town included, in one hour to an hour and three quarters.

Before that, from 25 November to 8 December, great cities were made whole, by rules, on many seeds at once, judged mostly from maps seen from
above, in Unity on one computer. The chalk city's rounds 1 to 5 took two days (4 and 5 December), and at eye height it still looked like
boxes on flat ground. The guides and the building kit were already there. What changed is below, the most important first. One thing
more changed that nobody can take apart from the rest: the model that builds is a newer one (Opus 5.6, then 5.5).

## What to do

1. **See it as a player does, never from above.** Seven or eight views fixed at the start, at a person's eye height: from a boat
   300 m out, on the landing, the market, the narrowest lane, where a family lives, the great building's first sight, out over it all
   from the highest place one can walk to. At noon, in a low sun, and at dusk with its lamps. The plan from above is for the maker.
   **And from inside:** at the door of a home looking in, from its bed or hearth looking back, upstairs, and the great building's hall. What is not among the views is not
   made. The first two places had no view from inside, and when the user asked to see the rooms, every home had one table, two seats and a lamp in the same
   spots, and an upper floor with no stair (2026-12-22).
2. **A picture in seconds, with no Unity.** The kit bench (`tools/kit-bench`, its `scene`) draws the whole town from any eye. A round of
   twenty pictures takes minutes, so five or six rounds fit in an hour. If a thing cannot be drawn there yet
   (soft grown shapes, lamps, shade, water that mirrors), the maker adds it to the bench that same hour.
3. **Look, write down what is wrong, mend it, take the WHOLE set again.** At full size, every picture, its faults in plain
   words. At least five rounds. Both workers mended in the same order, and it is the right one: the outline and first sight; the big shapes
   and what they are made of; the street and the yard; life and light; order, so the main way is plain at a glance.
4. **One small whole piece.** One quarter of 25 to 45 buildings, on one ground shaped by hand for it. No seeds, no rules for every city,
   no second place until this one is right. Rules are drawn out of it afterwards.
5. **Rough and whole first.** Ground, plan and every kind of building stand within the first half hour, crude, and the first pictures are
   taken then. Never one perfect house alone.
6. **The idea is already written.** Each city had a guide of a dozen pages (who lives there, what they make, of what, what is done only
   there) before anybody drew. A place with no such guide gets one page first: `docs/design/cities/_template/`.
7. **One maker for all of it:** ground, plan, houses, clutter, light, the bench itself. Nothing waits for anyone.
8. **Freedom to start over and to dare.** The old city code is left alone and not patched. The boldest change made each place: the
   guide's hall was 10 m high, and the maker made the queen cap a living thing of 56 m; the stilt city was given a tide. Where the guide is
   changed, it is said, for the user to decide.
9. **An example to beat,** named in the brief, with its pictures.
10. **Walk it with a body.** The user, 2026-12-22: "Check that things like ladders don't end or start in walls." They did: an inn's stair ran head first
    into its own lower roof, a loft's stair was stopped at its third step, and one maker had hung a "rope ladder to nowhere" as a joke, which reads as a
    fault. A person-sized body goes from the quay through every street, in at every door, up every stair, on what is DRAWN and not on what was planned
    (`core/Experiments/WalkHomes` on `chore/walk-homes` is the rough first one). A stair's foot stands free and its head lands on a floor with room to
    stand; nobody's head meets a beam; nothing that looks climbable leads nowhere; a door leaf swings into nothing.
11. **Show it moving.** A walk through at a person's pace, filmed, is what the user asks for next, and it finds what still pictures hide: a bare corner,
    a wall in the face, a thing that pops.
12. **No slow checks until it is right.** Only the plain tests that keep it honest: nothing overlaps or stands in a way, every door
    and way is walked to from the quay, no way runs into water or off a cliff, every room is entered. They found real faults (a bridge
    through a market cap, crab pots in five rooms).

## Where people live, it must also work as a town

Read `town.md` beside this file and hold the plan to it: streets and flow, quarters, markets and squares, children's greens, water, work, light, its edge. The first two
places were given none of it; their streets and quarters came out right, and they had no green for children and no thought for water.

## What makes a place good

- Its outline from the sea could be no other place.
- One thing far bigger than you expect, seen, hidden and seen again on the way in.
- Big shapes, then a few middle ones, then small things in heaps, never spread evenly. No rows of equal houses.
- Narrow and wide; something overhead in the narrow ways; places to be sheltered in and places to look out from.
- Every way has a reason. A look round each corner that pulls you on.
- Two or three colours of its own and one that is rare. Things weathered in two or three states, not one.
- Buildings joined to the ground they stand on: steps, posts, footings, walls.
- What people make, dry, mend, sell and leave lying. People, not markers.
- A low sun, a little haze, lamps at dusk. The bone city, made the same evening by the same brief but on the older
  bench with a flat sky and no lamps, its houses far apart on open ground, came out a notch below the other two: light and closeness are half of it.
- Streets that hold you: houses close enough that a lane is a room.

## What it does not give you

- **It is not yet in the game.** The bench's light, sea, trees and people are stand-ins, and its low sun flatters. The game must be given what the
  bench does (the shade under a cap, lamps, haze), and then be looked at again.
- **It is far too heavy.** 1.4 to 4.7 million triangles whole, where a settlement far off may have 150,000 (D53): distance shapes, and small things drawn
  as copies of one, come next.
- Ground close to the feet is the plainest thing in every picture.

## For whoever sends the brief

- Rooms, town and walking go in the first brief, not in a note an hour later: added afterwards they cost as much again.
- A report is not the end of a maker who has a note to read: the ships' maker reported, read the note and went on, and a second maker sent meanwhile did
  the same work twice. Look whether it is idle before sending another to the same place.
- One branch joins a town whose rooms and plan were made apart, once, and everybody after takes that one.

## When it is done

Pictures and three short files in `docs/design/studies/city-from-ground/quarters/<place>/`: README (what a builder with Unity does next, what the
user decides), plan (its five, why each way is there, the rounds with what was wrong in each, what is weak), kinds (each building against the
guide, line by line, and its cost). Show the user five pictures: from the sea, the landing, the great building, a lane, dusk.

## The same way for other things

The heart of it is 1 to 3: seen as the player sees it, redrawn in seconds, judged and mended by its maker until it is right. It made the
clouds, the sea and the people of the same evening. Before starting on anything seen, ask: what are its eight views, and how can they be
drawn in under a minute each? If they cannot, make that first.

