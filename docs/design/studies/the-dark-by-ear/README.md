# The dark by ear

What the way into the cave city, its great hall and being afraid sound like (brief 320). A page to listen to: `pages/dark-by-ear`. The sums are
the game's own C# (`unity/Assets/Boat/Scripts/Sound/Cave*.cs`); nothing in the game plays them yet.

**Nobody has heard it.** Its maker has no ears: every judgement here is from measurements (`tools/dark-by-ear/listen.mjs`) and from a picture
of the sound (`heard.jpg`, a row a minute). What only an ear can say is listed under "What is weakest".

## What was found

1. **Fear is made by what stops,** and the rock does it unasked: the sea is gone after the dive, the stream after the crawl, one's own echo in the clay.
   In the dead end the page falls from about -37 to -71 dB for five seconds: no breath, no drop, no echo.
2. **A step that comes back after a second and a half needs a wall made for it.** A hall 300 m across, of plain rock, gives only a long wash. The step stands out
   once three things are so: the far wall is one smooth face of flowstone that curves about the ledge, the ledge lies in a niche like a shell, and
   the roof and sides are broken rock that swallows. Then it comes at 1.5 s and again at 3.0 s, 24 and 6 times as strong as what is round it.
3. **The hammer comes back three times** where it is struck near the ledge: after 1.4, 2.3 and 3.0 s. From the smithy across the lake it does not come back so clearly.
4. **A murmur of many voices is taken for water** as long as it comes round corners: only its low half is left. It turns into people on the last twenty metres.

## The score

The page takes 5 minutes 40. The real way is an hour; this is its order, not its length.

| From | Where | What is heard | What has stopped |
|---|---|---|---|
| 0:00 | the sea cave | the sea behind, shingle underfoot, one drop in the roof | |
| 0:19 | into the water, a stand, two deep breaths | wading, water against rock ahead | |
| 0:33 | the dive | a dull rush, one's own strokes | everything above |
| 0:44 | the pocket of air | one's own breath, very near; lapping | |
| 0:53 | the second dive | as before | |
| 1:05 | the other side | water running off, a drop; then the stream | **the sea** |
| 1:16 | along the stream | the stream, two drops, one's steps with a long tail | |
| 1:28 | the stream goes into the rock | it falls behind, duller | |
| 1:43 | the crawl; **first asking** | cloth, stone, breath, all close | **the stream; the tail of every sound** |
| 2:15 | the tall crack; **second asking** | the air's breath, from the right ear to the left; the walls hum a little (240 Hz) | |
| 2:54 | the edge of the hole; **third asking** | a drop near the feet that is answered from far below; a pebble that falls, and goes on falling | the air |
| 3:17 | the wrong way | steps that get shorter and shorter | the far drops |
| 3:33 | the dead end | **nothing, for five seconds.** Then a friend, low, from behind, though they stand to the right | **one's own echo** |
| 3:43 | back, and round the hole | the echo again, which is a relief | |
| 4:03 | the way down | steps, drops | |
| 4:28 | one stands still | water ahead? | one's steps |
| 4:49 | out on the ledge | the tunnel falls away | the walls |
| 4:55 | the ledge | one step: it comes back, and again. The murmur is people. A hammer, three times back; a boat against a stone | |
| 5:16 | the friend calls out | the call goes round the hall for five seconds | **the town: all of it, at once** |
| 5:24 | | one voice answers, low; then work and talk come back, over six seconds | |

## Signs to learn by ear

| Sign | What it is | What to do |
|---|---|---|
| a murmur that has no single drops in it and does not get wetter as one nears | many voices: the hall | go towards it |
| a drop at one's feet whose answer comes from below, late | an edge | stop, let a pebble fall and count: one second is a house, three a church tower |
| lapping, short and close, and no air | water that fills the way: a dive | |
| one's steps lose their tail, no drop, no air | clay on all sides: a dead end | turn round |
| the air is loudest in a narrow place and passes from ear to ear | the way it goes is the way to the hall | follow it |
| breath louder than steps | rock within an arm's length | duck |

## The town in the hall

They speak low because the hall keeps a word for five seconds. When somebody shouts, everybody stops until the hall has done with it, then one answers, low, and only then do they go on: it is manners, and it tells
a stranger more than a scolding. In the hour of the light they are 2.4 times as loud, with the hammer and the boats at work (a button at the page's end).

## What the drawn way in gives back (brief 314, `feature/hollow-way-in` at 93c69de6)

The same sums asked of its real rock, nothing merged (`tools/dark-by-ear/drawn-told.json`, ready to be played). "Dies" is the time to a thousandth of the loudness, middle notes.

| Place | Dies | |
|---|---|---|
| the crawl, the way round | 0.15 s, 0.1 s | dead, as it should be |
| the squeeze, the breathing crack | 0.5 s, 0.6 s | the crack hums at 315 Hz |
| the pocket | 0.8 s | |
| the canyon, the low arch, the chimney's foot | 1.5, 1.0, 1.2 s | |
| the grey hall, the still pool | 5.9 s, 5.4 s | longer than a church: moss, clay or fallen rock would tame them |
| the black hall, 68 m by 50 | 7 s | a wash, **no step that comes back**: 68 m can give 0.4 s at most |
| the ledge | 0.7 s | its hall is still a stand-in |

So the step after a second and a half belongs to the **great hall**, not the black hall, unless the black hall grows to 260 m.

## How it is worked out

- `CaveEcho`: rays leave the sound, lose at each wall what it drinks (wet rock little, clay most, high notes first), and what comes back to the ear is kept by when, which side and how high.
- `CaveAnswer`: samples of it, for any player of sounds. In a very large hall far returns are lifted by one number (`Lifts`): headphones are not as quiet as a cave. It is the only thing chosen by hand here.
- `CaveWays`: a sound goes the shortest open way and is heard from the last corner it came round.
- `CaveAir`, `CaveRecipes`: the air's breath, each drop's own beat, and a drop, a pebble and a hand made from numbers.

Asking the plain stand-in takes half a second a place, the drawn rock several: so it is asked ahead, at chosen places, and kept. It is not something to do while walking.

```sh
python3 tools/sound/town.py fetch docs/research/sound/dark-by-ear.json <raw>     # the recordings
dotnet run --project tools/dark-by-ear/Told -- sounds <folder>                   # four small sounds; put them in <raw> without their .wav
python3 tools/sound/town.py make docs/research/sound/dark-by-ear.json <raw> <clips>
node tools/dark-by-ear/make.mjs --told --clips <clips>                           # the page, in out/
node tools/dark-by-ear/listen.mjs <folder>                                       # how loud each leg is; 40 s
dotnet build tools/dark-by-ear/Told -c Release -p:Way=<clone of feature/hollow-way-in> -o <bin> && dotnet <bin>/darktold.dll tell tools/dark-by-ear/drawn-way.json <told.json>
```

## What is weakest

1. The voices are shuffled syllables of real people and may sound like a fault.
2. The murmur is three old studio recordings of crowds; close by it may sound like a foyer.
3. In front and behind are hard to tell apart in headphones. The three askings only use left and right.
4. The steps are shoes on tile. Bare or wet feet were not found.
5. The page stops if a phone locks its screen; it asks for the screen to stay on where the browser allows that.
6. No film with its sound yet: the drawn way in has none to lay it on.

## For the user to decide

1. **May the great hall's far side be one white, smooth, curved wall?** Proposed: yes. It is what gives the step back, and it would be the first thing the light touches.
2. **"Three times, the last after nearly two seconds"** (`docs/design/cities/hollow/README.md`): from the ledge the rock says 1.5, 3.0 and 4.6 s. Proposed: change the sentence.
3. **Does the town fall silent when somebody shouts?** Proposed: yes, as above.
