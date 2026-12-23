# Tunes of the Kingdom: physics and sound in Tears of the Kingdom

https://youtu.be/N-dPDsLTrTE, GDC Festival of Gaming (Nintendo's technical director, physics lead and sound
programming lead), GDC 2024. 190k views, 7.4k likes, 435 comments, 62:41, uploaded 2024-05-22.

Picked as the first note of the sound theme: a studio's own talk, very well received for a GDC talk, from a channel
no note has read for sound, and on the one part of game audio the six open sound experiments (#1335 to #1340, each
on how one sound is made) leave out: how every sound carries through the world by one set of rules. The first half
(to 35:50) is physics; the sound half runs 36:25 to 59:55.

- **Tags:** sound-in-space, world-sounds, deed-sounds

The tag `sound-in-space` is new, added to the sound area by this note: nothing named how sounds carry, dull and echo
with distance and walls.

## What it teaches

- **A far sound is duller, not only quieter (43:10).** Volume by a distance curve is not enough: they also low-pass
  and add reverb as a sound goes away, so it sinks into the place's own sound; some sounds have a near and a far
  recording cross-faded by distance.
- **Air soaks up the highs (45:20 to 48:15).** Spreading alone (half as loud each doubling) would let a 100 dB
  rooster be heard 100 km off. Air absorption, stronger the higher the note and growing in proportion to distance,
  brings it down to a true range; they build it as filters tuned by distance. Demo: an arrow's hit and a vehicle
  blending into the field as it goes.
- **One rule of loudness for all (54:10 to 55:05).** Every sound follows the same rules, and the one number a
  designer gives a sound is its loudness; how far it is heard falls out of that. From the heart container to the
  storm cloud, every sound sits right in the world without hand-tuned ranges.
- **Echoes from the place (50:05 to 50:45).** Reverb is worked out, not set by hand: the room's size from the
  direction and distance of nearby walls, their absorption from what they are made of, the echo time by Eyring's
  formula.
- **Sound goes round walls (51:50 to 53:40).** The terrain's voxels (inside or not, near water) are searched for a
  path from the source to the player (not the camera); behind a wall a sound comes the long way round, duller; a door
  opening changes the path.
- **Sounds from the physics, none made for the thing (56:45 to 59:30).** A wagon is the wheels' roll, the bed's short
  rattles and the chains; a paddle boat the paddles' churn and the boards' splash against the water's drag. A system
  reads each body's motion, size and stuff and plays parts; the sound designers heard good sounds they never made.
  The director: "a physics engine for sound".
- The physics half (12:40 to 35:50) says the same in physics: everything driven by forces and joints, nothing moved
  by animation, so players' builds never break the world; water drag by the face turned to the flow (25:10).

## Against ours

- **Ahead:** no recordings at all; every sound is made from numbers by seed (`Noise`), where they record and layer.
  That fits our rules (made from numbers, D2) and their talk's own aim, sounds from rules, more fully than theirs.
- **Level:** one-shots are asked for by name (`Sounds.Once`) from any module, a recipe each, as their parts are; the
  surf is heard from where the waves truly break and sheltered by land between in a city (`Sounds.LandBetween`), a
  small case of their sound's path round walls; under water dulls everything by one filter (`Muffle`).
- **Behind, distance:** `Voices.Fall` turns only the volume down; a bell 400 m off has the same highs as at 2 m. And
  each call sets its own near and far by hand (24 calls outside the sound module), where theirs is one loudness per
  sound and one law. A player cannot judge how far off a thing is by its colour of sound. #1414.
- **Behind, contacts:** a hull hitting a rock, the dock, sand or another boat makes no sound at all (`Boat`'s
  collisions only feed `Afloat.Touch`); with ramming and boarding coming (D24), a crew should hear a hit before
  they look. Only the raft's loose logs knock. Their wagon and paddle boat show the way: parts' sounds from the
  physics. #1415.
- **Behind, echoes:** no echo anywhere: not in a cave, a hut, a city street, nor off a cliff at sea. At sea the echo
  off a cliff is also a warning sign (sailors in fog sounded a whistle and timed the echo), which fits D2. #1416.
- **Not for us:** interactive music woven through the play (38:35 to 41:50); we have no score. The voxel path search
  is too much for an open sea with few walls; rays to nearby faces (#1416) are enough.

## Experiments

- #1414 far sounds lose their highs (air absorption by distance), with one loudness per sound.
- #1415 a hull's touch heard: thud, scrape and hiss from the contact's force, speed and what it hit.
- #1416 echoes off cliffs and walls, a horn in fog to hear land near.
