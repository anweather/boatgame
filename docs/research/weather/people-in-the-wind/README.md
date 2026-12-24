# People on foot in the great storm

The user, 2026-12-22: "at what point is a storm so big that it's not safe to be out in at all, even on the land, it
blows you away." A study in plain C#; nothing in play is changed. The real numbers and their sources are in
`storms-nobody-can-stand-in.md` (branch `chore/T162-video-research`), the storm is #1626's.

The storm has had a shape and an eye since (#1648): `../storm-shape/README.md`. This is the storm as it was before, flat for 19
minutes; the study's program now draws the new one, and drew this at commit `9631ed8d`.

![Where on the home island a person could stand, at five moments of the storm](on-foot-in-the-storm.png)

## The answer

1. **The storm we have is already past standing.** Its wind is 36 m/s and its gusts 51. In the open a grown person is
   knocked down on wet grass from a steady 22 to 26, once the gusts are counted.
2. **Not everywhere.** At its height a person keeps their feet on 39% of the island: behind the hills and in thick palms.
   On 36% they can only crawl, 20% (the ridges) carries them off, and 5% is under the sea.
3. **The 24 are well placed.** Where they sit the gusts are about 15 m/s, and a grown person can stand all through it.
4. **One step stronger (45 m/s) breaks the village's story:** no building of the nine keeps its roof. At 70 only 6% of the
   island can be stood on, leaning, and even in the 24's hollow you can only crawl.
5. **An eye changes who is safe.** The wind comes back over the hill, so the village becomes kinder and the hollow where
   the 24 sit gets nearly twice the wind.

All the tables are in [numbers.md](numbers.md).

## What a body can stand (`SailorInWind`)

Feet slide when the push of the wind passes their grip. A body topples when a gust comes quicker than a lean can follow. The
steady wind, in m/s, at which someone of 75 kg begins to slide:

| stance | wet grass | dry grass |
|---|---|---|
| upright | 26 | 34 |
| leaning | 29 | 38 |
| crouching | 35 | 46 |
| crawling | 44 | 59 |
| flat | 64 | 85 |

The tests hold it to the note: a 45 kg person moved at 20 and knocked down at 31; the Mount Washington deck at 45 (one does
it, most fall, all crawl back); Mawson's men leaning in spiked boots, hurled on bare ice, and down on their faces in a lull;
nobody standing at 54; a tornado's 398 m.

- **Hands help, for a while.** Both hands on something keep a crouching person in place at 38 m/s with gusts. They tire: a
  whole grip lasts 18 s, half a grip 79 s, a fifth 9 minutes.
- **A rope stops you being carried, not falling.**
- **A palm is a poor thing to tie yourself to.** By the ruin's own rule every palm within 70 m of the fire comes down.

## The wind over the island (`WindOverHome`)

From the game: the storm's wind, way and gusts (`WeatherAhead`), the gust cap of 1.4, and the ruin's sums for rough land,
the lee of a hill, the lee of a home and wind near the ground. The game had no sum for three things, so these are mine:

- **A wood** takes up to 35% off, by how many standing palms are in the 60 m upwind.
- **A crest** quickens the wind by up to 60%, by its height over the ground on either side (Taylor and Lee's rule of thumb).
- **A palm outside the village** falls where it feels 28 m/s, by the ruin's kind of sum for a hut.

**Found on the way: the storm has an edge but no middle.** The wind goes from 6 m/s to 36 in about a minute, stays exactly
there for 19 minutes, and stops in one. Pictures 3 and 4 differ only by the fallen palms. The edge is already good. The rest
wants a shape: a rise to the height, and a tail.

## Stronger, and with an eye

What a person in the open could do, 16 minutes in, as a share of the island:

| storm | stand (walk or lean) | only crawl | carried off | homes and sheds with a roof |
|---|---|---|---|---|
| 37 m/s, ours | 39% | 36% | 20% | 4 of 9 |
| 45 | 24% | 39% | 32% | none |
| 55 | 15% | 23% | 56% | none, all nine down |
| 70 | 6% | 16% | 73% | none, all nine down |

**Where could anyone be?** At 45, behind a hill. At 55, low behind a hill. At 70, only deep in the lee of the big hill, and nowhere near
the village.

**With a still eye of three minutes** the wind comes back from the land side. Within 400 m of the fire:

| storm | could stand before the eye | after it | the same place both times |
|---|---|---|---|
| 37 | 36% | 74% | 30% |
| 45 | 10% | 61% | 6% |
| 55 | 2% | 40% | none |
| 70 | none | 6% | none |

- **What stops being a shelter is the hollow.** The gusts on the 24 go from about 15 m/s to 26. At 37 all 24 can still stand,
  leaning. At 45, 14 of them can only crawl. At 70, 21 would be carried off.
- **The buildings do not get worse:** each of the nine feels less wind from behind the hill than off the sea.
- The far shore, the calmest place before the eye, becomes the windward one.

## Played by three simple sailors

Each storm has an eye, still from about minute 8 to 11. They never hold on to anything, so this is their worst case.

| | 37 m/s | 45 | 55 |
|---|---|---|---|
| **Heeds the signs:** leaves with the others 19 minutes before | sits it out, never falls | the same | the same |
| **Is late:** on the landing when the wind strikes | knocked down by the fire within a minute; crawls and lies flat by turns; in the hollow at minute 6 | knocked down, crawls 90 m, thrown at minute 6 and carried 61 m: wakes on the beach | thrown 55 m at once, pinned, taken at minute 6: wakes on the beach |
| **Runs out in the eye** for the old net-mender | at the door in 40 s; the old one walks slowly; the wind is back when they are 50 m short; in at minute 16 | crawls the last 45 m for 8 minutes; in at minute 19 | flat for much of it, knocked down once; in at minute 20 |

- **Three minutes is just too short to fetch someone old,** which is what makes it a choice.
- **At 37 the run is not needed.** The net-mender's hut keeps its roof, and staying in it would be the better answer. The walk-in
  hut and the weaver's lose their thatch at about minute 9, so someone left in one of those is the one to run for. That
  minute falls inside the eye, so it must come a little earlier in a storm that has one.

Minute by minute: [numbers.md](numbers.md).

## The strength I would choose

**Ours, 37 m/s, with a three-minute eye.** It already does everything asked for: you lean, you crawl, you lose your feet, and a
ridge carries you off. Four homes still stand in the morning, someone late can still get through by doing it well, and the 24
are safe on both sides of the eye. At 45 the village is gone, and being late means being taken.

## How it could feel in the hands (no new button, D7)

| the wind where you are (gusts) | what you do | what you see and hear |
|---|---|---|
| under 15 m/s | walk | grass flat, a low roar from the sea |
| 15 to 28 | push the stick; you go slower into it and are hurried along with it | the view tips into the wind by itself; the roar rises before each gust and the grass goes white toward you |
| 28 to 40 | upright you are staggered, then knocked down. Press rest while moving, as today, to crouch | your own hands come down into view on the grass; rain flies level; palms crack |
| 40 to 60 | crouch and keep still in the gust, move in the lull. Close a hand on a post, a rock or a rope to hold on | the hand shakes, then slips finger by finger as it tires. No bar, no number |
| over 60 | lie down (rest again), or be behind something | the ground against your cheek; nothing but noise |
| thrown | nothing: your hands open and what they held is gone | the world turns over, you slide, you fetch up. Carried 60 m or into the sea it goes dark, and you wake on the beach |

The sign for every step comes before the step (D2): the whitening grass, the roar, and what the last gust did. A crewmate's hand
gets you up in 2 seconds; alone it takes 30.

**The eye:** the noise stops as if a door had shut. You hear dripping, and someone calling from the village. The cloud stands
in a ring. Then the far side of the hill begins to roar.

## What Unity needs to try it

1. `SailorInWind` and the wind's sums moved from the study into the game, the island's shares worked out once on a worker as a
   coarse map (8 m cells were enough here) and one lookup a frame.
2. Walking (`SailorWalking`) takes the pace and the push from it; the fall is today's `SailorKnocked`, which needs a slide and a
   tumble in place of lying still; being taken is `WashUp.Lose`.
3. Crawling is new: today's crouch at half pace could stand in for it in a first try.
4. Holding on ashore is new: hands today take hold of things on boats. Posts, rocks and rope ends need a grip that holds the body.
5. The view's tilt, the roar that leads the gust, grass whitening by gust, level rain.
6. For the eye: `RuiningStorm` needs a still middle and its wind turned round after it, and the ruin a second side.
7. In co-op each machine moves its own sailor from the shared clock and seed, as with gusts now.

**The first try, small:** a debug key that sets the storm overhead, steps 1 and 2 and the tilt. Walk from the fire to the
hollow and see if it is frightening or only slow.

## What I am unsure of

- **Every sailor number between the sources is a judgement:** how much of a gust a lean can follow (half), how slopes count (no
  more than 15%), a hand's hold (300 N) and the grip of sand and rock. The hands' tiring and the crest's rule are from memory of the
  literature, not looked up.
- **The game's gusts are kinder than real ones:** they come and go over seconds. Real ones would knock people down sooner.
- **Nothing flies.** Boards, thatch and falling palms would hurt before the wind did, and are left out.
- **One island (seed 1).** On another the hollow and the hill lie differently.
- The eye is mine: its length, and that it passes over the village.

## Run it again

`dotnet run --project core/Experiments/PeopleInTheWind -c Release -- <folder>` (about half a minute, the same every time) writes
`numbers.md` and the picture's parts in `<folder>/drawn`, then `node core/Experiments/PeopleInTheWind/draw.mjs <folder> <out.png>`
draws it. The tests: `dotnet test core/Tests.Integration.Villages --filter PeopleInTheWindTests`.
