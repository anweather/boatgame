# The sea by ear (`-ears`, brief 222, 2026-12-23)

Places 1, 2, 8 and 9 of ten: at the steering oar, at anchor on a still night, the deck in a gale and in the great storm, below deck
at night. **An agent made this and cannot hear: nothing here says that it sounds good.** What there is: the game's own raft and
ship sailed with no Unity, both ears rendered from where a player stands, pictures of sound, two machine listeners, and tests.

```
python3 tools/sound/takes.py docs/research/sound/the-sea-by-ear.json . <recordings> <wavs>        # the banks and SeaPieces.cs
dotnet core/SoundRender/bin/Release/net8.0/soundrender.dll sea-by-ear <out> <wavs> <-sound-3's banks as WAVs>
python3 tools/sound/hear.py <out> docs/design/studies/the-sea-by-ear                              # the user's clips
```

The recordings (freesound's 128 kbit/s previews, all CC0, each page read for its licence) are not in the repository; who made each is
in `unity/Assets/Resources/SoundParts/Sea/CREDITS.md`. A file is `<freesound's number>.mp3`.

## What makes a sound now

Nothing is a loop turned up by speed, and nothing by a clock or by chance. Water strikes a side when it climbs that side; wood groans
when its load has moved farther than its grip; the sail speaks by the angle the wind meets it at; crests are heard where the game's own
waves break. The rules: `unity/Assets/Boat/Scripts/Sound/CLAUDE.md`, "The sea by ear".

## The numbers

| Place | Loudness, dB: now, -sound-3, new | Quietest and loudest second, new | Things that fall due a minute, new |
|---|---|---|---|
| The oar, a breeze | -26.0, -30.2, -32.6 | -37.6, -28.9 | 81 on the water, 9 drains, 89 of wood and rope |
| At anchor, a still night | -27.9, -31.7, -51.1 | -58.6, -45.3 | 25 laps, 24 drips, 28 of wood and rope |
| At anchor in a swell | -26.6, -31.2, -42.8 | -47.4, -38.4 | 69 laps, 43 drips, 46 of wood and rope |
| The raft in a gale | -20.5, -24.3, -24.5 | -27.1, -20.4 | 85 on the water, 15 crests, 109 of wood and rope |
| The great storm, the ship | -18.5, -23.6, -22.3 | -26.3, -19.2 | 50 on the water, 38 crests, 82 of wood and rope |
| Below deck, a fresh breeze | -21.9, -23.5, -32.5 | -40.3, -26.9 | 95 through the planks, 80 of wood |
| Below deck, a gale | -18.9, -21.4, -27.7 | -34.2, -22.4 | 81 through the planks, 115 of wood |

From the still night to the great storm: 9 dB today, 8 with -sound-3, 29 now.

**Distance from the real sea heard from a boat** (T181's seven kept measures against six recordings; inside is under 1.86): the oar 2.01
today, 1.43, 0.91 now; the gale 1.96, 2.30, 0.55; the great storm 2.13, 1.02, 1.74; below deck 2.17, 3.04, 1.44; the still night 4.70, 0.80,
3.07, outside, as a night with no sea in it should be. **Read it with care:** the sets are small and were put together again for this round
(T181's own files are not on this machine), and two of the six are recordings ours is cut from (the breeze's, which is
-sound-3's sea too, and the gale's).

**Brief 221's listener and critic** (`sound.mjs critic`, `feature/ears-for-the-deaf`), told only the files' names; the weight is how much
stands out as wrong. Today's are its own renders of the same places:

| Place | Today, taken for | Weight | New, taken for | Weight |
|---|---|---|---|---|
| The oar | Pink noise 68%, "static hiss" | 5.5 | Boat 59%, ocean 40%, "water lapping against a wooden raft" | 0.0 |
| At anchor | Pink noise 55%, white noise 24% | 7.1 | Boat 49%, rowboat 29% | 0.5 |
| The gale | Pink noise 69%, "static hiss" | 4.7 | Waves 56%, ocean 56%, wind 39% | 0.0 |
| The great storm (today's is our render) | Pink noise 60%, "static hiss" | 0.7 | Waves 54%, ocean 51%, "a storm at sea" | 0.0 |
| Below deck | Pink noise 73%, "static hiss" | 4.7 | Boat 62%, ocean 50%, wind 48% | 0.0 |

**The weights are not quite one to one:** its own places are also asked whether they are known for where they are, and ours, by their names,
were not; that question is part of today's weight at all but the storm. What each is taken for is the fairer half. It cannot be trusted
with everything: bubbles in the open sea pass it, its models may know freesound's recordings, and it does not name the timber below deck,
which ought to be heard there.

**Costs:** the banks 3.8 MB in the build (8.6 MB with -sound-3's, of 20). In memory about 340 s of loops and 84 s of takes as floats,
37 MB; the 106 s of -sound-3's sea and wind and the old hull and creak (60 s) are not made then, so about 23 MB more than -sound-3. At
once: at most 11 takes and 17 loops, of which the unheard are paused; about ten sound at one time. The rules cost about 0.05 ms a step
(.NET, four renders side by side), 60 steps a second at most, on the main thread; on the audio thread nothing is added but the voices.

## The rounds

1. **Whole and rough.** Eight places. Fault: a clatter, ten things a second on the raft, 2,000 creaks a minute below deck; below deck
   louder than the gale on it.
2. A strike must stand out from that side's last ones; each part of the boat rests after it has slipped. Fault: pointed too high, the raft
   was turned the wrong way, and no luff was heard; the ship's three sails were judged by the worst.
3. The listener put to every bank: the block a frog, the rigging a gong, the wind over the tops rain, below deck a cupboard and a voice.
   Other recordings for all four.
4. **Two of the free recordings were short loops** (freesound 637980 and 274799): four "takes" of the drain were one. Every source is now
   looked through for a stretch that comes back; only one turn of those two is used. Drips were a tap's hiss: another recording, fewer, lower.
5. The tests found a take that could follow itself, and one crest heard twice from two places beside each other. On a still night the
   wood was silent: it now gives at smaller loads, more softly. The luff louder; below deck a gale louder than a breeze.

6. The critic took the great storm for a jet engine: its lowest notes had been lifted and slowed too far, and the moan stood too steady
   over it. Both down.

## What was looked for and not found

- **A gale at sea with no shore in it.** The gale's and the storm's beds are strong wind over waves on a coast. What the listener says of
  them ("surf") is true. An open-sea gale from a sailing boat under CC0 was not found.
- **The wind:** T181's was one 68 s storm, thin. The wind in the ears is now 200 s of gusts from another (freesound 876000), broad from 30
  Hz to 4 kHz with no tone in it; the moan apart from it, from wind round a house in Newfoundland (575272) and a howl (117610). Neither is
  a real rope: the recordings of masts and shrouds had halyards pinging on metal in them, a chime the game does not want.
