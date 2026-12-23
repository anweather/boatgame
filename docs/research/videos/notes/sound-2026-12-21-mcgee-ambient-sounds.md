# How to create beautiful ambient sounds for a game (Marshall McGee)

https://youtu.be/5fJZmO7NdMI, Marshall McGee (122k followers), a game sound designer once at a studio, now making
his own fishing and sailing game. 64.2k views, 4.3k likes (6.7% of views, very high), 121 comments, 14:02, uploaded
2024-05-19.

Picked as the fifth note of the sound theme, the least covered: a well-made tutorial with the result playing in his
game all through it, very well received for its kind, from a channel no note has read (the three talks before were all
GDC's). The four notes before read how one sound is made, how it carries, how the sounds at once are weighed and how a
town sounds; none read the bed of sounds that is always there outdoors on an island and a shore, which is most of what
a player of ours hears. His game is an island and a boat on a calm sea, close to ours.

- **Tags:** sea-and-wind-sound, world-sounds, sound-in-space, deed-sounds

## What it teaches

**Directional and not (3:20 to 3:58).** The always-there sounds (birds, wind, waves, insects, leaves) are split into
those heard from everywhere at once (the wind's bed, played flat) and those from a place (birds, waves on the shore).
All placed tires the ear; all flat sounds flat. A good bed is a mix of both.

**The bed as shaped noise (4:00 to 5:35).** The wind's bed starts as pink noise, chosen because it has nothing in it to
catch or hear repeat. He takes a beach recording he likes, measures its spread of loudness across the pitches, and puts
that on the noise as an EQ: the noise then "sounds like the beach", with no event in it. Everything catchable is laid
on top as short sounds.

**A scatterer, not a loop (6:37 to 8:25).** One script for all of it: a set of short sounds and a least and most time
between them; it picks a sound, waits a time between the two, plays it, again (raindrops every 0 to 0.1 s, gusts every
5 to 10 s). Then a box: each sound plays from a point inside it; the box can ride with the player. "The only looping
sound in this entire video was the noise loop" (13:27).

**Creatures far enough off not to be hunted (8:43 to 9:35).** Bird and insect calls played close and loud make a player
look for a bird that isn't there; he dulls their highs, adds a touch of reverb and spawns them only on the box's skin,
always some way off.

**The shore without the spline's jump (9:44 to 11:25).** Waves must come from the shore, not ride with the player. The
usual way, one sound at the nearest point of a line drawn along the shore, snaps from one side to the other as you walk
a curved shore, "zipping around my head"; most games then turn off direction entirely. His answer: each wave plays from
the nearest point inside the shore's box, so its direction holds.

**Things that answer the wind (11:38 to 12:32, 13:10).** "A completely still tree doesn't make any sound": each wind
gust sends an event and the leaves rustle for a couple of seconds on it. Next he would have the wind creak the dock, and
a wave hitting the boat shake the tackle box.

**Birds from the voice (0:15 to 2:15).** A bird's call slowed three octaves, mimicked by whistling into a phone,
sped back up; pitched a little down a bird sounds rarer and stranger.

## Against ours

- **Ahead:** every sound from a real thing. Our birds' cries come from the birds of a colony near the ears, at moments
  fixed by the seed and the clock (`WorldSound`, D2), the surf from where the waves break by the same numbers they are
  drawn with (`SurfHeard`); his creatures are made up in a box round the player and dulled so nobody looks for them,
  which in our game would be a false sign (D2: every sign is read from the world).
- **Ahead:** what plays is the world's, not chance. His scatterer is random time and place; ours picks each take by the
  seed and the count, the same on every machine (two players hear the same).
- **Level:** the wind heard with the gusts. With `-sound-2` the wind in the ears swells with the game's own gusts read
  1.5 s ahead (`SeaRecipes.GustHeardAt`), and the rain and the wash rise with each gust; the same event-driven idea.
- **Level:** the bed with nothing to catch. Our `-sound-2` wash and wind are noise shaped over seconds with no tone
  standing over it (`NewSoundsTests.MidPeaks`), and `-sound-3` mixes them from recordings held to a fingerprint of a
  real set (T181); his spectrum-matched noise is a cheaper cousin of the fingerprint, worth keeping in mind if a bed
  still sounds thin.
- **Behind:** the surf's direction. Ours is one voice set straight onto the nearest breaking water every half second
  (`WorldSound.Surfing`), the very spline he warns of: off a headland, at a bay's mouth or between two islands it leaps
  from one ear to the other, and a whole beach round the ears narrows to a point (#1512).
- **Behind:** the boat working. Our hull is a loop turned by speed through the water (`SeaRecipes.HullLoud`, silent at
  rest), a thump off a crest, and the mast's creak only past 55% of its strength (`StrainSign.MastCreak`, the warning).
  At anchor in a swell or hove-to in a blow the raft and the ship make no sound of their own; his dock creaking with the
  wind and the tackle shaken by a wave is the missing layer (#1513).
- **Behind:** the land in the wind. Ashore only the wind in the ears and the surf are heard; the palms and trees sway
  by the gusts (`SwayPlan`) with no sound, and nothing (no insect, no leaf) marks a wood from a beach (#1514).
- **Not for us:** made-up creatures and calls scattered round the player for mood (a false sign, D2); recordings
  bought from a library (ours are made from numbers or free, CC0, recordings).

## Experiments

- #1512: the surf heard from a few points along the breaking shore, gliding, so it never jumps across the head (Tags:
  sound-in-space, sea-and-wind-sound).
- #1513: the raft and the ship heard working in the sea: slaps where a wave strikes, soft groans at the roll's turn,
  gear knocking on a lurch, kept apart from the strain's creak (Tags: deed-sounds, sea-and-wind-sound).
- #1514: the islands' palms and trees rustling when a gust reaches them, upwind first (Tags: world-sounds,
  sea-and-wind-sound).
