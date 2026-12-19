# Lessons learned from a decade of audio programming (Guy Somberg)

https://youtu.be/Vjm--AqG04Y, GDC Festival of Gaming (555k followers), Guy Somberg of Telltale Games, GDC 2014,
uploaded 2016-08-08. 148k views, 4.6k likes (3.1%, high for a GDC talk), 111 comments, 26:14.

Picked as the third note of the sound theme, the least covered: a talk by the man who wrote thirteen audio engines
(Hellgate London, BioShock 2), very well received for a programming talk. The two notes before read how one sound is
made (water) and how one sound carries (Tears of the Kingdom); nothing yet read how the sounds playing at once are
weighed against each other, the mix, which is what our `Voices` does. Same channel as the Tears of the Kingdom note,
but no other talk found on the mix had a transcript and the numbers.

- **Tags:** sound-mix, deed-sounds

The tag `sound-mix` is new, added to the sound area by this note: nothing named the mix, the voices' pool and which
sound gives way when too many play.

## What it teaches

- **Playing sounds is cheap; the mix is the hard part (3:15 to 3:40).** Mixing is adding signals sample by sample, and
  vectorises; what is hard is deciding what the player hears: how the ambience and music mesh, what grows louder in a
  given moment (footsteps when sniping, so one hears someone creep up).
- **The biggest hammer is turning down what matters less (4:18 to 5:20).** Distance, cones, ducking; and mix states
  (snapshots): a whole mix faded to and from on a game event.
- **Much of audio technology is not playing sounds (5:22 to 5:55).** Most playbacks of one sound, stream limits, and
  virtual voices: a sound less important is cut out of the mix entirely, to be heard again if it matters again.
- **Walter Murch's rule of two and a half (6:05 to 7:50).** Mixing THX 1138, Murch found one or two walkers' steps must
  each be in sync; past two and a half it is no longer each step but "the sound of footsteps". In Hellgate London and
  BioShock 2: each sound a most-playbacks within a radius; in a circle round the sources all but that many are cut. It
  keeps every direction (two from the left, two from the right, two behind) while the mix stays clean and cheaper; all
  played at once "starts to sound like noise".
- **"Let the most important sounds shine" (7:50 to 8:10),** or for a programmer: give the sound designers tools to.
- **Speak decibels (9:05 to 9:50):** 6 dB is half or double; the first four lines of every engine he writes convert
  decibels to a level and back.
- **Solve the real problem (10:05 to 11:20):** asked for "a list of sounds played at random on a timer", build the tool
  for the background it is meant to make.
- **Small engine habits (12:55 to 14:55):** start a sound paused, set its place and level, then let it go, or it pops at
  the wrong level for a block; hand out a number for a playing sound, not an object that can outlive it; return a valid
  number even if the sound failed to load, so a caller does not ask again every frame.
- **Listen to your games (18:40 to 19:15):** learn to tell a discontinuity from a buffer underrun by ear; "there is no
  substitute for listening to your games in as many situations and speakers as you can".

## Against ours

- **Ahead:** no middleware and no recordings to load: every sound a recipe in plain code, held to real recordings by a
  fingerprint and tests (`SeaRecipes`, `core/Tests.Sound`), so his warnings on memory taken from sound and on streams
  do not bite. And the levels are measured on the game clock every scripted run (`SoundMeter`: each voice group, any
  voice 15 dB over the rest), a check most engines he describes never had.
- **Level:** decibels are the unit of the meter and the notes; a one-shot is placed, levelled and pitched before
  `Play`, so no pop; sounds are asked for by name (`Sounds.Once`), an unknown name a warning and not a sound, close to
  his always-valid handle; under water and inside a hut the whole mix is dulled (`Muffle`), a mix state of his kind;
  the birds' cries are capped at ten a colony.
- **Not for us:** ducking (B64, the user: hard hearing in a storm is the point); "make the important sound shine" here
  means not losing it, not turning the rest down. Music mix states; we have no score.
- **Behind, which sound gives way:** `Voices.Play` takes the next free of 40 voices and, when all are busy, cuts the
  next in its round, however near and loud, and it starts a sound already past its far or too faint to hear. In a storm
  at a village, with rowing, knocks and thunder, and with ramming and boarding coming (D24), the sound cut could be the
  hit that matters. #1436.
- **Behind, the crew's feet:** `DeedSound` plays only this machine's player's steps, landings and splashes; a crew mate
  walks, climbs and goes overboard in silence, heard only by voice. With four on a deck, Murch's rule (at most two sets
  of feet close together) would keep it from a clatter while each still says where a mate is. #1437.
- **Behind, listening:** the sound's own guide says nobody has listened to it yet; the levels are sane by number only.
  His strongest lesson. Not an experiment (the switches `-sound-2` and `-sound-3` already wait on the user's ear);
  the curator's to schedule.

## Experiments

- #1436 when the voices are full, cut the sound quietest at the ears, and never start one already too faint to hear.
- #1437 crew mates' steps, landings and splashes heard where they are, kept clear by Murch's rule of two and a half.
