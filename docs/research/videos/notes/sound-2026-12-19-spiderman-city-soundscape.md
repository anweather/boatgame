# Designing the bustling soundscape of New York City in Marvel's Spider-Man

https://youtu.be/idGHSezExTs, GDC Festival of Gaming (555k followers), Alex Previty and Blake Johnson, audio designers
at Insomniac Games, uploaded 2021-10-04. 13.1k views, 372 likes (2.8%, high for a GDC talk), 15 comments, 58:08.

Picked as the fourth note of the sound theme, the least covered: a studio's own talk by the two who built the thing.
The three notes before read how one sound is made (water), how a sound carries (Tears of the Kingdom) and how the
sounds at once are weighed (Somberg); none read how a *place* is made to sound, and our great city sounds of nothing
but its surf (the user, S03: "it's like the only thing I can hear in the city"). Same channel as two notes before, but
the only talk found on a town's whole sound with a transcript; the Sea of Thieves sound videos found were trailers of
a few minutes. The first half (to 26:30) is the city's bed, crowds, spaces and weather; the second the cars. This
note adds the tag `place-sounds` to the sound area: nothing named the sound of a town as a place, its people and its
work.

- **Tags:** place-sounds, world-sounds, sound-in-space, sea-and-wind-sound, sound-mix

## What it teaches

**A bed with nothing to catch, and the catchable played apart (5:44 to 9:24).** A busy city must sound busy for ten
hours without tiring the ear. They took recordings of New York and ran them through a room-tone maker and a smearing
effect until only the city's spread of energy across the pitches was left: no horn, no whistle, no voice, nothing the
ear can pick out and so nothing heard to loop. Everything catchable (horns, sirens, shouts, dogs, building work) was cut
out into banks of one-shots and played back on top at random, in three layers: close at street level, the city further
off, and a sky layer (planes, helicopters) for when the player is high. Each layer was mixed by where the player was.

**The edge of the city as a line (9:54 to 10:54).** Outside the city, on the sea wall's road, the city must be heard
from the city: a path drawn round its edge carried one emitter that followed the player along it, and volumes inside
turned the all-round bed off and the placed one on.

**A crowd as a few points (10:54 to 12:27).** Not one voice a person: every five to ten people make a cluster, one
emitter at its middle, moved every few frames and stopped when the cluster thins. Its clip is mono far off and spreads
wide close up, which both wraps the listener in a crowd and hides where the clusters are placed wrong.

**Many fixed emitters, most of them asleep (12:57 to 14:30).** Every vent, air conditioner and window carries a sound,
placed in the art's own prefabs. The engine puts any emitter past its own furthest reach to sleep, so the audio engine
never hears of it; without that the game crashed.

**Spaces measured from the buildings (16:19 to 17:50).** 500 roads, 1,200 alleys, 8,300 buildings: placing a volume
for each alley and courtyard by hand took two or three days a district and broke at every change. The technical art
team generated them from the buildings' shapes, each kind (alley, courtyard, park) its own reverb, delay and mix.

**Height turns the mix (18:21 to 19:30).** The player's height over the street drives, continuously, the blend between
layers, their loudness, their brightness (high and low shelves), the reverb and delay.

**Districts, crowds and the hour (20:00 to 24:45).** Each district has its own mix and its own walla, recorded in its
languages, and its street music its own kind. A count of the people and cars within a radius of the player, made into
one number, leans the bed up where the street is full and down a few blocks on. The rain bed is turned by a ray from
the hero to the ground, and umbrellas and bins carry rain emitters by their stuff (22:03 to 23:44). Night re-colours the
bed colder and emptier, with dogs and racing cars turned up.

**Cars (26:30 to 47:00).** Engines by a granular engine model on a made-up speed-to-revs curve, at most about seven at
once; a horn picked at random once per car and kept for its life, so the same car never honks two ways (32:56 to
33:57); brake squeals by the distance to the thing stopped for and the speed; tyre noise by speed, wetter over puddles;
a whoosh baked with its Doppler played on two or three cars as the player swings past.

## Against ours

- **Behind:** a town as a place. Our great city is heard by its surf (sheltered by its land, S03), its doors and the
  village fires; its people (`CityPeopleFace`, placed by the hour from the seed, the same on every machine) make no
  sound, and there is no murmur, no work and no difference between the market and a back lane, by day or by night. A
  crowd as a few cluster points, louder by how many are near, would make a city heard from the water and in fog, and
  lived in from the street (#1444).
- **Behind:** the place around the ears. Outdoors our wind plays by the air's speed alone (`SeaSound`), the same in a
  walled lane, under trees and on a bare summit; only a village hut dulls it (`Village.Indoors`), and no space has a
  room or a reverb. Their spaces measured from the buildings, and height turning the mix, would let a player hear
  shelter and height (#1445). The echo off a cliff or a wall for a crew in fog is #1416.
- **Behind:** the rain one bed wherever the ears are; theirs turns with the ground under the hero and rings on things
  by their stuff. That is #1430 (a comment there names this talk).
- **Level:** the catchable sounds apart from the bed. Our `-sound-2` and `-sound-3` loops run 31 to 40 s and the
  recordings' mixer plays no piece again until three others have (`PartsMixer`); the thunder, the birds, knocks and
  steps are already seeded one-shots on top. Their trick of stripping every catchable event out of the bed is worth
  keeping in mind for the sea's and the wind's loops if the ear still hears them repeat.
- **Level:** shelter indoors as a mix state: our hut dulls the wind and rain as their volumes change the mix.
- **Ahead:** a sound placed from the world's own numbers. Our surf is found every half second at the nearest water
  that breaks the open sea's waves, from the same numbers the waves are drawn with, where their city's edge was a
  line drawn by hand and its volumes partly placed by hand.
- **Ahead:** a choice kept for a thing's life. Their horn needed a "random switch" so one car kept one horn; ours picks
  each take by the seed and the count (D2), so the same knock or step is the same on every machine and every run.
- **Behind (already filed):** emitters asleep past their reach, and caps on how many play: #1436 (a comment there
  names this talk).
- **Not for us:** cars, engine models, tyre squeals and the swing's Doppler whooshes; a district's walla recorded in
  languages by actors (no players yet speak the world's tongues, and our sounds are from numbers or free recordings).

## Experiments

- #1444: a city and a village heard as places: a murmur from the crowd's clusters, by how many are near, seeded work
  sounds, thinner by night (Tags: place-sounds, world-sounds).
- #1445: the wind and the sea heard by how open the place around the ears is, on a summit and in a lane (Tags:
  sound-in-space, sea-and-wind-sound).
- Comments on #1430 (the rain by the ground under the ears) and #1436 (emitters asleep past their reach).
