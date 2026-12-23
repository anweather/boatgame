# Sound localization 1: how two ears tell where a sound is (M. Christian Brown, MIT, 2013)

- **Link:** https://youtu.be/Z937cqa--P8 (read on MIT's own page, which prints every word with its time:
  https://ocw.mit.edu/courses/9-04-sensory-systems-fall-2013/resources/lec-20-sound-localization-1-psychophysics-and-neural-circuits/)
- **Channel:** MIT OpenCourseWare (6.6M followers); lecture 20 of its course 9.04, Sensory Systems, whose hearing half
  is taught by a professor at Mass Eye and Ear, a Boston hospital. No note had read it
- **Numbers:** 12,940 views, 231 likes (1.8%), 5 comments, 77:15, given in autumn 2013, uploaded 2014-10-28
- **Why this one:** sound had five notes, every other theme six. The five read how water is made, how a sound carries,
  the mix, a town and the outdoor bed. None asked how a listener tells where a sound is, and the game leans on that:
  in fog home is found by the dock's bell (#40), and by D60 a reef on a moonless night is heard, not seen. It was the
  second choice. YouTube refused the captions of the first (below) at the first ask, what its makers wrote for
  Audiokinetic is on pages that refuse automated reading, and GDC's own library shows no words or slides of it, so
  this run took a lecture its publisher prints for anyone. It is light on views, as a long lecture is, and here for
  who tells it. Searches: sound that tells a player things; 3D sound on headphones; games played by ear; hearing under
  water; wind in the rigging (nothing); a ship's sounds (only loops to sleep to); how ears locate a sound
- **Read beside it, named where used:** the same course's lecture 14, on the outer ear (https://youtu.be/jdiy_lV2xno,
  its last eight minutes) and lecture 21, on echoes (https://youtu.be/A11axifKMtQ, 36:15 to 45:40), both printed by
  MIT too; Seidman and others, "Evaluation of Noise Exposure Secondary to Wind Noise in Cyclists", 2017 (the abstract,
  https://scholarlycommons.henryford.com/otolaryngology_articles/65)
- **New tag:** `hearing-where`, in the sound area: nothing named how a listener tells where a sound comes from
- **Tags:** hearing-where, sound-in-space, sea-and-wind-sound, world-sounds, seeing-the-wind

## What it teaches

Times are lecture 20's unless another is named.

- **Two ears give two clues (4:47 to 6:21, 13:18 to 15:26).** A sound off to one side reaches the near ear first, and
  reaches the far ear fainter, because the head is in the way.
- **The lag is tiny and regular (18:45 to 20:51).** None dead ahead, 0.6 thousandths of a second at the side. A plain
  ball the size of a head predicts it almost exactly.
- **The shade depends on the note (21:24 to 23:30).** At 200 Hz the sound bends round the head and both ears hear it
  alike, even from the side. At 1,000 Hz the far ear is 6 to 8 dB down, at 6,000 Hz 20 dB.
- **So low notes are placed by the lag and high ones by the shade (25:34 to 29:47).** Above about 1,600 Hz the lag
  stops telling which ear came first, but for the moment a sound starts.
- **How fine it is (24:01 to 25:34, 31:21 to 35:32).** People hear a sound move by 1 degree from dead ahead if it is
  low, by 3 in the middle notes and 2 in high ones. They notice a lag of ten millionths of a second, or 1 dB more in
  one ear. Up and down is far coarser, about 30 degrees (11:07 to 11:37).
- **Ahead and astern are the same to both clues (40:39 to 41:39).** They "are equivalent for front and back". The
  outer ear tells them apart. Without it people mix the two up, so experimenters often just tell them it is in front.
  Its folds work by sound bouncing off them and cancelling part of itself (lecture 14, 79:11 to 80:46), so they have
  something to say only about high notes, from about 4,000 Hz up (our sum, from their size).
- **A class finds jangling keys with its eyes shut (36:04 to 40:39).** Keys are all high notes. Most point within 20
  degrees. With one ear plugged one of them is 45 off. With the other ear's folds squashed too, one is 90 off, and "it
  all sounds the same".
- **On headphones (42:49 to 45:26).** With the two clues alone a sound moves from side to side but sits "on the
  surface of your head", not "way out there". A low note louder in one ear never happens in nature, yet is plainly
  heard.
- **When an echo is an echo (lecture 21, 37:18 to 43:36).** More than about 10 thousandths of a second late, it is a
  second sound. Sooner, it melts into the first and only makes the place sound live. An ear places a sound by its
  first few thousandths and ignores what follows.

From 53:00 on it is about how the brain does it, which we don't need.

## Against ours

Read: `Voices`, `SeaSound`, `WorldSound`, `SurfHeard`, `Lightning`, `DockBell`, `NetVoice`, `WindLines`, the project's
audio settings, `fog.mjs`, the measured sounds (`docs/research/sound/numbers.json`), #40 and D60.

- **Ahead: there is something true to find.** Each guiding sound comes from where the thing is, the same on every
  machine: the surf within 4.5 degrees of the breaking water, the bell and a mate's horn on their bearings (#40). And
  the wind that passes the ears is worked out every frame, bearing and all. The world gives an ear all it needs.
- **Level: left and right.** Unity's own panning makes a sound louder in the ear it is nearer. By a plain pan like it
  a sound is about 7 degrees off the nose before one ear has the 1 dB more that people notice (our sum), against 1
  degree in life. That is fine enough to steer by.
- **Behind: ahead and astern sound the same.** We have no spatialiser (the plugin that gives each ear what a real one
  would get), and by Unity's manual its own panning only "regulates the gains of the left and right ear
  contributions". Surf alike in both ears on a black night is dead ahead or safely astern, at even odds. It grows no
  louder either: it is at its full from 200 m in (`SurfHeard.Near`). Turning the look tells, for a player who thinks
  of it. #1680.
- **Behind, but it matters less than it looks: home in fog.** The check that brought a raft home by ear 5 times of 5
  (`fog.mjs bell`) steered at the bell's place on the map, so it never asked what an ear makes of it. A throwaway sum
  did (20,000 rafts, 300 m off, with no sense of ahead or astern): turning toward the louder ear brings every one
  home, the slowest tenth 20 seconds later. The bell itself is 99% between 300 and 1,600 Hz, with nothing for an ear's
  folds to work on. Part of #1680.
- **Behind: the wind has no bearing.** `SeaSound` works out the wind at the ears, keeps its strength and drops where
  it comes from. Sailors turn their head until both ears hear it alike, and are then facing it
  (https://lifeofsailing.com/post/how-to-read-the-wind-when-sailing). Players of a VR sailing game asked its makers
  for that
  (https://www.marineverse.com/feedback/marineverse-sailing-club/binaural-audio-cues-to-tell-the-direction-of-the-wind).
  By day ours is seen in the air and on the water; on a moonless night its lines are down to a tenth of their
  brightness. #1679.
- **Behind: thunder and a whirlpool come from nowhere.** Both play the same in both ears. Thunder tells how far a
  storm is, by its delay, and not which way, which only the flash shows, to whoever was looking. The whirlpool is
  heard from about 760 m, long before its pull, and not where it lies. See below.
- **Not for us:** up and down. Thirty degrees is the best people do, and nothing in the game turns on it.

## Found on the way, for the curator, not filed

- **Thunder and the whirlpool's roar given a place** need no experiment. `Lightning` asks for its thunder at no place
  (`Sounds.Once(sound, null, ...)`) though it knows where the flash was, and `SeaSound`'s roar has none though
  `Whirlpools` knows each middle. A near crack from its bearing, a far rumble spread wide, the roar from the
  whirlpool.
- **The surf's last 200 m.** Nothing in its sound says a crew is closing on it. Told to #1414, whose high notes coming
  back could be the sign.
- **Under water** sound is four times as fast, so the lag shrinks to a quarter and a diver can hardly tell where a
  sound is. Ours keeps its left and right there. Our own reasoning, not the lecture's.

## Left for later sound runs

- **"Overwatch - The Elusive Goal: Play by Sound"** (Scott Lawlor and Tomas Neumann of Blizzard, GDC 2016,
  60P0hzTTJ4Q, 40k views, 61 min): what each sound should tell a player, and which comes first when many do. This
  run's first choice, and the one to read once YouTube answers.
- **"The voice of the natural world"** (Bernie Krause, TED 2013, 1.3M plays there; TED prints its words): how a wood
  and a reef sound when they are alive and when they are not. For what an island sounds like from the anchorage.

## Experiments

- #1679: the wind heard by which way you face, so a crew can find it by ear on a black night (Tags: hearing-where,
  sea-and-wind-sound, seeing-the-wind). Do this one first: real sailors do it, and in the game it is the wind's voice
  played twice.
- #1680: whether a crew can hear a reef ahead from a reef astern, as now, by turning, and with ears made from numbers
  (Tags: hearing-where, sound-in-space). One web page can hold both, and neither needs Unity to be answered.
- Comments on #1414 (dulling a far sound takes the notes that place it; the surf's last 200 m) and #1416 (how late an
  echo must be to be one, and short sounds for it).
