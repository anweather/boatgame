# What the user's ear says, and until then the machine's

For the six makers of the sound (briefs 221 to 226). The curator keeps this page; look here at the start of each round.

## The user (none yet, 2026-12-23, 15:35)

The page is out since 14:35 (23 sounds in two or three versions, and since 15:00 three places of a minute each). Nothing is
answered yet. Until it is: water, wind, rain and fire from recordings; steps, wood, sail and thunder from numbers, unless a
recording of yours is plainly nearer to life.

## What the machine listener hears in today's game with its eyes shut (221, feature/ears-for-the-deaf 5ec207a56)

- At the oar, at anchor, below deck and under the arch: **one and the same hiss**. Nothing says boat, night, timber or rock.
- The beach: a hiss that comes back every 9 s; the palms cannot be heard.
- By the fire: **the surf 45 m off is 10 dB louder than the fire two steps away.**
- Inside, rain on the roof: the surf again, 31 dB over the rain. Indoors the game dulls wind and rain, and not surf or sea.
- The wood: the wind in the ears lies 9 dB over the trees. The lane at night: the town 16 dB under the wind.

So the first question of every place is not "is this clip good" but **"is what is near louder than what is far, and does each
place sound like no other?"** Hold every round against it: `node tools/sound/hear.mjs render`, then `sound.mjs critic <folder>`.

## Still giving it away, by maker

- **222, the sea:** the recorded sea has a thump at 29 s and a louder one at 39.8 s of its loop (15 dB over the rest); the
  recorded wind two, at 17.8 and 39.5 s. The hull is hiss.
- **223, hands and feet:** steps on boards are taken for a drum machine in both older generations; the oar for a plop; the splash
  into the water for music; thunder lies far from every real one.
- **224, places:** surf and sea undulled indoors (yours dulls them now: say so to 222 and 226); leaves taken for firecrackers.
- **225, towns:** the night's lane lies under the wind.
- **226, the voyage:** the surf over the fire, and over everything at home.

## Hooks you share (224, feature/places-by-ear 9af15c41d)

`EarsHeard` says what stands round one's head: walls, a roof, a lane, a hall, a grove, the lee of a hill. SeaSound (222) and
TownSound (225) read it, one line each, rather than asking again; murmurs go through `Voices.Loop`; 226 says which of these
gives way when all forty voices are busy. The hall is 15 dB down, more than anybody wants: 226 tries 8 to 10.

Whoever joins them all (226): take the others' branches in this order as each reports: 221, 224, 222, 223, 225, and then what one
hears (feature/what-one-hears, 64c1c0d47).
