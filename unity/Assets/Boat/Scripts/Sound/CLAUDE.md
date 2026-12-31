# The sound (B05)

Code in `Assets/Boat/Scripts/Sound/`. All made from
numbers, no recordings but under `-sound-3`, below (`Noise`: `Maker`, `Loop`, `Once`, fixed seeds, D2).
The user has judged some of it by ear in play (B80, B190, S03, E1338); the other levels are sane by number only. It has been pictured and measured beside real
recordings with no Unity (T179, `../../../../../docs/research/sound/first-look.md`).

**When the speakers change** (a headset pulled out, `SoundAgain`): Unity loses every clip a script made and stops all that plays. With `-ears` each loop is given again from its kept samples
(`LoopsHeld.GivenAgain`) and the short sounds get new clips (`OneShots.Again`), half a second after the last change; the voices' taps are made anew (`NetVoice.SpeakersChanged`). The town's sounds (`TownSound`)
and the game without `-ears` stay silent until the next start. A new sound that keeps its own clip must take part.

**The recipes are plain sums (T179):** every sound's recipe (its name, length, seed and sum, `SoundRecipe` in `Maker.cs`)
and the levels and pitches the owners turn it by are in plain files Unity and the core both compile: `SeaRecipes`
(`SeaSound`'s), `DeedRecipes` (`DeedSound`'s), `WorldRecipes` (`WorldSound`'s, the surf's crash in `SurfHeard`),
`AskedRecipes` (the names', `AskedSounds`) and the thunder's `Sky/ThunderSound`; `Noise.cs` only makes Unity's clips
from them. A new sound's recipe goes in one of these, so `node tools/sound/sound.mjs render` writes it as a WAV
(`core/SoundRender`) and `core/Tests.Sound/RecipesTests` holds it.

**The second recipes, `-sound-2` (E1335, #1335 to #1337; off by default, the user's ear decides):** `NewSounds.On`
(`Maker.cs`) picks, through `SeaRecipes.WindPlayed`, `SeaPlayed`, `RainPlayed` and `WorldRecipes.SurfPlayed`,
`FallsPlayed`, `StreamPlayed`, `Fire2`, new loops for the wind, the sea, the rain, the surf, the waterfall, its stream
and the fires: water with a middle made of noise (E1338, the user: the bubbles of E1335 sounded "weird", blips and fizz
over the water): the sea's and the surf's wash swelling and brightening unevenly over seconds, the waterfall broad and
steady, the stream a texture of about 750 tiny events a second each dying within 13 ms (`StreamGrains`,
`StreamRingsAtMost`), no ringing tone standing over the noise (`NewSoundsTests.MidPeaks`, held under the real sea's
2.2%); the rain as drops, the wind puffing over 1 to 5 s; each 31 to 40 s long so none repeats
within 30 s at the highest pitch the game plays it, and as loud as the old (`SoundRecipe.rms`: scaled to the old clip's
RMS, peaks softly limited). With it the wind in the ears is turned by the game's own gusts read 1.5 s up the gusts'
drift (`SeaRecipes.GustHeardAt`, `WindGusts.Drift`), so a gust is heard before it strikes, louder and steeper
(`WindLoud`), and the rain and the wash rise and fall with each gust (`GustShare`); all the fires share one clip, each
from its own place in it (`WorldRecipes.FireStart`). Cost: 238 s of clips (about 21 MB as floats, against about 4),
about 0.3 s to make in .NET at a start. `node tools/sound/sound.mjs render <folder> -sound-2`;
`core/Tests.Sound/NewSoundsTests`; the before, after and real sheets and `listen.html` from
`node tools/sound/sound.mjs compare docs/research/sound/E1335.json --out unity/Builds/sound/E1335`, the rounds in
`../../../../../docs/research/sound/E1335.md`.

**Feet, knocks, thunder and oars, `-sound-2` too (E1338, #1338 to #1340):** steps on boards (`DeedRecipes.Boards2`:
struck deck modes, `Noise.Tune` and `Noise.Ring`, a heel, a slap and a toe), on sand (`Sand2`, a dull crunch of grains),
wading as separate sloshes (`Wade2`), each step's take and pitch by the step's own count (`StepTake`, `StepPitch`,
`Seeded`); every knock as a struck wooden body with a click (`AskedRecipes.Knocks2`, `Played`; the logs' `Knock2`); the
thunder (`Sky/ThunderSound.Heard`, `RolledSamples`): one roll a strike by its distance (near under 2 km with its crack,
middle under 5 km, far), building over 0.5 to 2.5 s and rolling in lumps for 9 to 16 s, duller farther, two takes each
picked by the strike's moment; the oars one stroke of five takes (`Oar2`: a catch, the pull's wash, a knock in the pin,
water running off and drips), take, pitch and level by the stroke's count and side (`OarTake`); the sail's flap cracking
unevenly with low thumps (`Flap2`), the mast creaking at uneven moments with a knock now and then (`Creak2`), the hull a
40 s loop (`Hull2`), the gong blooming after the strike (`Gong2`). The switch is `NewSounds` (`World/NewSounds.cs`, so
the sky's thunder reads it). Cost: about 21 s of new one-shot clips (1.9 MB as floats), the thunder's six rolls 92 s (8 MB, each
made on its first ask), the hull's and the flap's and the creak's loops 72 s (6.4 MB, against 11 s); a few ms to make
each one-shot. The rounds in `../../../../../docs/research/sound/E1338.md`, the sheets from
`node tools/sound/sound.mjs compare docs/research/sound/E1338.json --out unity/Builds/sound/E1338`;
`core/Tests.Sound/FeetOarsTests`, `core/Tests.Sky/ThunderSoundTests`.

**Round three, `-sound-2` too (E1348):** the surf a second loop, its foam's hiss (`WorldRecipes.SurfRun`) turned by the
breaking wave's own phase (`SurfHeard.RunLoud`, `RunPitch`: running up the sand after the crash, fading, a darker draw
back before the next); the rain two loops, light (`SeaRecipes.RainLight2`, the `rain` voice) and heavy (`Rain2`,
`SeaSound`'s `rainHeavy`), crossfaded at equal power by how hard it rains (`HeavyShare`, `RainLightLoud`,
`RainHeavyLoud`; each clip quieter than the old rain so its drops' peaks have room, `LightRms`, `HeavyRms`); every knock
of a door, peg or pole one of four takes (`AskedRecipes.KnockTakes`), each once in four plays, with its pitch and
loudness, by the count of that name `AskedSounds` keeps (`TakeOf`, `PitchOf`, `LoudOf`); the sand's three takes further
apart; the birds' cries (`WorldRecipes.CriesPlayed`: the tern a rasp, the booby a honk, the frigatebird a drumming); the
wind a low band under 100 Hz. `WorldRecipes.StreamPlain`, a stream of plain fluttering noise, is rendered beside the
babble for the ear to pick and not played. The measure of what the ear picks out of water (`events_per_s`,
`tools/sound/picture.py`) and the rounds: `../../../../../docs/research/sound/E1348.md`; `core/Tests.Sound/VariedSoundsTests`.

**Sounds from recordings, `-sound-3` (T181, D58; off by default, the user's ear decides):** the sea, the wind, both
rains (`SeaSound`), the surf, the waterfall, its stream and the fires (`WorldSound`) play loops mixed from pieces of
free recordings (CC0) instead of the recipes. Each sound's **bank** (one Ogg Vorbis, `Assets/Resources/SoundParts/`,
credits in `CREDITS.md` there) is cut by `node tools/sound/sound.mjs parts` from `docs/research/sound/T181.json`,
which also writes each piece's length (`RecordedPieces.cs`, not by hand); its plan is in `RecordedParts` (loop length,
layers, spans, fades, seed, loudness); the plain mixer `PartsMixer` (core and Unity) lays seeded spans of the pieces
into a loop whose end runs into its start, each layer its own pieces, no piece again until three others have played;
`RecordedSounds` (Unity only) loads the bank, mixes once and lets the bank go, and with no bank plays the recipe. Under
the switch the loops' pitches bend a quarter as far (`RecordedParts.Pitch`), the surf plays at its mean loudness
(`SurfHeard.Heard`: the recording has its own waves) with no run up the sand, and both rains crossfade
(`SeaRecipes.TwoRains`). Every mix is held to its **real set** by a proved **fingerprint**
(`tools/sound/fingerprint.py`; `node tools/sound/sound.mjs ground`, `scoreall <folder>`, `blind`); the proof, the scores
and what only the ear can settle: `../../../../../docs/research/sound/T181.md`. Cost: the banks 4.8 MB in the build;
362 s of loops as floats (32 MB) once made. `core/Tests.Sound/PartsMixerTests`.

**One sound out of seven, `-ears` (brief 235; a part of `-all-new`, on since D66; the user's ear decides).** The parts below (the ears, the voyage's
levels, places, the sea, hands and feet, the living of towns, what was silent) play as one. What holds for all of them:
- **A new sound:** a short one by `OneShots.Play` (a bank and its cut, or a recipe: made on a worker, played when ready, laid into a clip that goes
  round), a loop by `Voices.Loop(group, null, ...)` and then `LoopsHeld.Into` (mixed on a worker, kept packed as `HeldSamples`, let go when nobody has
  heard it for two minutes). A bank is read by `BankReader`, a piece a frame. Never `Noise.Clip`, `Resources.Load` or a mix on the main thread.
- **How loud:** its group's line in `Truly`; a volume set by hand is multiplied by `NewSounds.Unlifted`.
- **What gives way** when all forty voices are busy: `WhichPlays.Matters`: what one is doing last, then what warns, the crowd, its work, birds, an echo first.
- **Nothing stops or drops in one step** (the user, 2026-12-24: "the sound cutting out"): what stands between the ears and a sound shades it by the way round it
  (`WayRound`, eased; a crate or a log took 12 dB off the surf at once before, 134 times in ten minutes on the first island), a wood gone out of reach dies away before
  the next is heard (`Groves.Leaves`), and a short sound is never laid into a clip still playing while another is free (`ClipsRound`).
  `core/Tests.Integration.Islands/NothingCutsOutTests` walks the first island for ten minutes and lists every fall of 12 dB in a tenth of a second.
- **What is dulled:** all that is placed, by `EarsHeard`; what goes all round says so (`Voice.bed`); the boat one stands on is not walled off from itself.
- **Two of a kind:** a town's own recordings keep what no person makes and its crowd, the living has the rest (`TownOrLiving`). On land the open sea is a quarter
  as loud, for the surf is there. Crickets are many and none for long (`NightSingers`). A small surf has no rumble and falls off sooner (`SurfHeard.LowCut`, `SteepBy`).
- **Memory:** 78 MB at the very most, 18 MB in the build (`core/Tests.Sound/SoundHeldTests` adds it up: a new bank goes in there).
- **Hear it with no Unity:** `node tools/sound/voyage.mjs ears [only=home,walk]` (`core/SoundRender/OneSound`: the raft truly sailed, home and a great town with
  their people, both ears, the room, the ceiling) says what is noticed first at fifteen places; `python3 tools/sound/steady.py <folder>` finds a pitch that goes on too
  long; `node tools/sound/voyage.mjs page` makes the user's page (`docs/design/studies/all-by-ear/`). No Unity has played it and nobody has heard it.

**The ears, `-ears` (brief 221):** brings `-sound-2` and `-sound-3` with it, and every kind of sound a
level of its own (`EarLevels`, by the voice's group; 1 for all without the switch), written by the bench. Stand in ten places and listen
with no Unity: `node tools/sound/hear.mjs [place]`; ask a machine what it hears: `node tools/sound/sound.mjs listen <wav>`, `critic <folder>`
(`../../../../../docs/research/sound/ears.md`, with where it may be believed). `core/Tests.Sound/EarLevelsTests`.

**Where one is, by ear, `-ears` (#1414, #1416, #1430, #1445, #1512, #1514; in `-all-new`, on since D66, turns `-sound-2` and `-sound-3` on; the user's
ear decides):** the plain sums: `EarPlace` (93 rays round the ears, three a frame, and the ground a way off: how open, how roofed, the door, the lee,
the height; eased over 0.5 s), `Stuffs` (what a wall swallows, gives back and lets through; guessed from a thing's or its material's name), `RoomMade`
and `RoomEcho` (six first echoes and a tail, faded from room to room), `Farness` (the air's dulling, smeared edges, land's shadow), `EarWants` (what each
ear is to get of a sound at a place, all round, on things or one's own), `EarPath` (two ears: lag, shade, darker astern; `-ears speakers` leaves the lag
out and leans harder), `EchoBack` (a cliff or a stone wall answers `EchoBack.Answers`' groups), `SurfLine` (five points along the surf), `Groves` (stands of palm,
leaf, reed, grass, needles, each by the gust over it), `RainOn` (thatch, deck, sail, leaves, sand, water, hat, the drip after). Unity's thin side:
`EarsHeard` and `PlacesSound` on the listener, `RoomPlayed` before `UnderEar`, `EarPathPlayed` on every voice (`Voices` makes its sources flat and hands
the fall to the path). Under it `WorldSound` plays no surf and no wood of its own, and a hut is not `Sheltered`. The banks: `RecordedParts.Places`
(`PlaceParts.cs`), `docs/research/sound/places.json`. A town's voices (`TownSound`) keep their own fall, walls and
doors (`Voice.workedOut`) and take the two ears and the room. The murmurs (`HumsHeard`) go the same way (`Voices.Placed`); crew voices (`NetVoice`) still use Unity's own pan and have no room.
Walks to listen to: `docs/design/studies/places-by-ear/`; `core/Tests.Sound/EarPlaceTests`, `EarPathTests`.

**The old song and the great storm, `-song` (#1628, #1648; on since D66, the user's ear decides):** the tune is data
(`OldSong`: a note's pitch, length and syllable; `Timed` lays it in seconds), sung by `SungVoice` (a pitch that slides and
drifts, harmonics weighed by the mouth's shape, breath; a `Singer` a voice), played by `SongPlayers` (the shell, five
cities' instruments), in a place by `Echoes`; the clips are `SongRecipes.All`, asked for by name through
`AskedRecipes.Played`. The storm's own sounds and how loud each is by its hour are `StormHeard` (`At(StormShape, since)`),
not wired to anything yet. `node tools/sound/sound.mjs song` makes the pieces to listen to, the score and the storm's
table; `core/Tests.Sound/SongTests`, `StormHeardTests`. What each is, costs and lacks:
`../../../../../docs/research/sound/song-and-storm/README.md`.

**A town's own sounds, -town-sound (on since D66; never compiled by Unity yet):** `TownSound` plays what `TownHearing` says
is heard, at most twelve, from the town's plain file and clips (`Assets/Resources/TownSound/`, public-domain recordings, credits
in `SoundParts/CREDITS.md`), while whoever lays the town has handed over its rooms and caps (`TownHeard.Here`,
`CapTownInWorld`). `TownHearing` is plain, and the browser hears by it too (`tools/walk-page/page/sound.js` through `rules.js`: `docs/work/one-set-of-rules.md`): after a change `node tools/walk-code/make.mjs`, then
`node tools/sound/town.mjs twin cap-landing`; `core/Tests.Sound/TownHearingTests` holds them together. What sounds, where and
when, and how to make it again: `../../../../../docs/design/cities/cap/sound.md`.
The home village is heard the same way (`-village-weather`): its list is written by `City/Game/HomeVillageHeard`, its three loops by `tools/sound/home-village.py`; rain takes a loop down by its `wet`.
**The animals people keep (#99):** free recordings, a file a take (`Resources/BeastSound`, public domain or CC0, credits beside them; 0.3 MB), listed in `BeastTakes`, read ahead in the
background by `BeastClips` and played by `AskedSounds` when asked for by name (`BeastSounds`, the city's); until a take is read, `YardRecipes`' sums for the crow, the
hens and the bark. The dog's claws, tail, scratching, sigh and sleep and the pig's sleep are always `YardRecipes`. Cut by `python3 tools/sound/beasts.py fetch|make <folder>` from
`docs/research/sound/beasts/beasts.json`. Before taking from a new place read its robots.txt and terms; one that refuses programs (freesound) is left alone: `docs/research/sound/beasts/README.md`. Judged by number only (`core/Tests.Sound/BeastVoicesTests`).

**The whole mix, `-ears` (#1436; off by default, with `-all-new` on; the user's ear decides):** one switch over all of it: it
turns `-sound-2` and `-sound-3` on (`NewSounds`) and then
- **how loud:** `Truly` holds how loud things truly are (dB as a meter beside a person standing there would read) and lays them on
  a loudspeaker's range at half the span (`Lufs`), so a still night is quiet and a storm loud. A loop's volume follows from its own
  clip's loudness (`Loudness`, LUFS), so **a new clip needs no new level**; a one-shot keeps its maker's level moved by its group's
  share (`Truly.Share`, dB; a group not in the table sounds as loud as without the switch). Nothing is turned down for a voice
  (`HumRoom.Share` is 1). To make a thing louder change its line in `Truly`, never another's.
- **the lift and the ceiling:** the listener lifts all by 14 dB and holds it under -1.5 dBFS (`SoftCeiling`, `EarCeiling`), so
  **a sound that goes round `Voices` must multiply its volume by `NewSounds.Unlifted`** or be 14 dB too loud (the friends' voices,
  the meteor's hum do).
- **which plays:** `Voices.Play` never starts what cannot be heard at the ears (-66 dB) and, with forty busy, gives the place of what matters
  least, and of those the quietest (`WhichPlays`); a loop unheard for 2 s sleeps and wakes in step (`LoopAsleep`, `Voices.Rested`).
- **nothing twice:** a loop over 10 s is read as seeded stretches laid over each other (`NeverTwice`, `EndlessRun`, a streamed clip),
  its slow swells evened (`Truly.Evened`); each one-shot a little apart in pitch and loudness (`NeverTwice.Jig`).

Heard as a whole: `node tools/sound/voyage.mjs` renders the voyage of twenty minutes (`core/SoundRender/Voyage`) as today, as
chosen and with `-ears`, and says what is noticed first at each place beside what should be
(`docs/design/studies/the-voyage-by-ear/`). `core/Tests.Sound/EarsTests`. No Unity has played it and nobody has heard it.

**Hands, feet, oars and hulls, `-ears` (223, #1415, #1437; off by default, a part of `-all-new`, the user's ear decides):**
under the switch `DeedSound` hands what the body does to `HandsAndFeetHeard`, and nothing of it is a kept clip: each sound
is a short list of real pieces laid in time (`TouchLaid`), mixed as it happens (`TouchMixer`, 0.11 to 0.17 ms a step in .NET)
into one of 26 clips that go round (`TouchSounds`; 3.4 MB, and the bank 11 MB as floats). The bank is
`Resources/SoundParts/touch.ogg` (about 1 MB; credits in `CREDITS-touch.md` there), cut by
`python tools/sound/touch-parts.py <root> <recordings> <out>` from `docs/research/sound/223-touch.json`, which also writes
`TouchPieces.cs` (not by hand). One recording a ground, so all a walk's steps are one pair of feet. The rules, all plain:

- `StepsHeard`: a footfall is a heel, the sole after it and the toe's push, their order, spacing and weight by speed, load,
  fall and turn; a deck is hollow between beams, a creaking board always the same board. `StepsGait` says when a foot falls.
- `Touches`: one rule for two things that touch (`TouchStuff`, thirteen stuffs): the squared speed and the lighter's weight
  make it loud, weight makes it deep, the softer of the two makes it dull, a hand on it makes it short; and what hands do in
  that rule (take, set down, haul, knot, lid, coins, carve, light, poke). A new thing is a stuff and a weight in `HeldStuffs`,
  an old asked name a line in `HandStuffs.Asked`; never a new recipe.
- `RowingHeard` (a stroke; `Apart`: two rowers come together over about seven strokes), `HullsHeard` (a hull on sand, rock,
  dock or hull, told by `Boats/HullTouched`), `BodyHeard` (breath only when spent, a shiver in cold rain, a cloak in wind),
  `WalkersHeard` (crew mates and whoever says `Faces/Walkers.Is`: the two nearest step by step, the rest one shuffle).
- `TouchLevels`: how loud each. Voice groups: `Steps`, `Hands`, `Oars`, `Hulls`, `Body`, `Others`.

`soundrender hands-and-feet <folder> <banks> [bare]` writes nine places three ways; the rounds and the numbers are in
`../../../../../docs/research/sound/223.md`; `core/Tests.Sound/HandsAndFeetTests`. Nobody has judged it by ear.

**A place that knows its wind:** `WindByShape` (plain) says from the shape round one how hard it blows there; `TownNow.air`, `over` and `from` carry it, and a town's
sound may come with it (`air`), with the drop (`over`), by the height one stands at (`high`), or fall round one (`scattered`). A town that says none of it is as before. The
walking page hands a wind over (`../../../../../docs/design/cities/peak/sound.md`), and in play `City/Game/TownInEarshot`; `core/Tests.Sound/WindByShapeTests`.

**The new cities in play (brief 414):** the same `TownSound`, a list a city (`Resources/TownSound/<place>.json`), laid by `node tools/sound/in-play/lay.mjs <place>` from its web page's
clips and `tools/sound/in-play/<place>.json`, never by hand. `TownHeard` may say more than rooms: `reach`, `grey` (a cloud round one: nothing far is heard), `lit` and `light`, `gone` and
`stirred` (the lift); a cave `comes` (each sound by its open ways and never through the rock: `LandPlan/Hollow/WaysHeard`, on a worker), `close` and `draught` (`City/Game/Hollow/HollowHeard`);
the city under the sea `ears`, how much of the water lies on each (`LandPlan/Deep/DeepEars`, `City/Game/Deep/DeepHeard`), in place of the plain dulling under water. A clip is held only while heard (`TownBank`), cut on a worker, streamed when a second or longer: never unpack a bank on the main thread. `TownHeard.Outside` says how much
of the sea, the open wind and the sky reaches such a place; `TownHeard.Under` what a step falls on. Hear it with no Unity: `node tools/sound/in-play/hear.mjs [place] [spot] [--out <folder>]`;
levels, sides, clips and memory: `node --test tools/sound/in-play/in-play.test.mjs`. What to listen for: `../../../../../docs/design/studies/414-the-cities-heard/README.md`.

## As a module (R25)

- **Is:** `Boat.Sound` (R22): every sound, the voices, the sea's, the deeds', the world's, under water. Not the ears'
  meter (`../Measure/SoundMeter.cs`, the measurers'): it puts itself on the listener when `SeaSound` finds the ears
  (`SeaSound.EarFound`), after the dulling under water.
- **Faces:** sounds are asked for by name (`Sounds`, World); it names nothing of the game's assembly. **May reference:**
  `Boat.World`, `Boat.Faces`, `Boat.Goals`, `Boat.Climate`, `LandPlan`, `Sky`, `Air`, `Far`, `Sea`, `Look` (the birds' kinds), `Land`, `Life`, `Boats`, `Player`,
  `Patches`, `BoatPlan`; `Unity.Mathematics`.
- **Shaders:** none. **Tests:** `core/Tests.Sound/` (`RecipesTests`, `LoopPitchTests`, `NewSoundsTests`, ..., with `MuffleTests` and `SurfHeardTests`, the Editor's too until #1548); its Unity tests in `Tests/`,
  `Boat.Sound.Tests` (R26): `AskedSoundsTests`, `SoundTests`. **Scene parts:** `Editor/`: `SeaSoundPart`, `SoundPart`, in `Boat.Parts` by
  `Editor/Boat.Parts.asmref`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs
  build`, `node tools/measure/sound/sound.mjs`, the quick scripted run's hash (its sound line).

## The voices (`Voices`)

- Keeps every sound the game plays: loops (`Voices.Loop`, turned up and down
  each frame by their owner) and one-shots from a pool of 40 (`Voices.Play`).
- Each is placed where it comes from and falls off with distance
  (`Voices.Fall`: full within its near distance, then near over distance, gone
  at its far) unless it is the player's own; or by a fall of its own
  (`Voice.fall`, a crew mate's voice by `NetVoice`'s curve) and made louder
  by `Voice.loud`.
- **Nothing ducks** (B64, the user: hard hearing in a storm is the point):
  the wind, wash, hull, rain, surf, thunder and sail are as loud whoever is
  speaking. A crew mate is heard by distance alone (`../Net/CLAUDE.md`).
- Thunder (`Lightning`, asked by name, below) and `SeaSound` play through `Voices` too.

## A sound asked for by name (`Sounds`, R12, D22)

- The land, the boats and the player do not build their sounds: they ask
  `Sounds.Once(name, at, volume, pitch, near, far)` (`Sounds.cs`, the world's
  module in `tools/work/modules.txt`, so any module may ask), and the hurry's lift is
  `Sounds.Lifted` (each loop's pitch is its owner's own times the lift, put on once: `LoopPitch`, B467; an owner that
  eases its loop, as `SeaSound` does, eases its own pitch with `LoopPitch.Ease`, never the lifted one it hears, or the
  lift compounds each frame; `core/Tests.Sound/LoopPitchTests`). The sound module answers (`AskedSounds`, registered at load
  in a build and in the Editor): each name's recipe and the voice group it plays
  in (the bell's `Bell: rung` and `Bell: flat`, the switches' `Gong`, `Offering`
  and `Calm stone`, the peg's `Peg: knock`, the hurry's told `Hurry: sign`, `Hurry: light` and `Hurry: wind`, C72; a charm's gather `Charm: swell`, `Charm: chime` and `Charm: fizz`, X28, its `Charm: dead` while spent and the great wave's `Charm: calls the sea`; a door's `Door: baleen`, `mat`, `planks`, `rattle` and `bar`, C64; the boat hook's `Pole: strike` and `Pole: fend`, B294; the ice's `Ice: crack`, `trickle` and `roar`, W05; the chart's `Chart: inked`; a board game's `Game: knock` and `Game: falling knock`), the clip made once on the first ask, its samples before that on a low worker: all the names one after another from the start (`AskedSounds.EveryoneAhead`, `SamplesAhead`, plain, `core/Tests.Sound/SamplesAheadTests`; #1647, a whale's song made on the first ask held a frame up by a tenth of a second or more).
  A name it does not know is a warning, not a sound. A new one-shot is a recipe
  in `AskedSounds` and a call where it happens. `AskedSoundsTests`.
- Thunder (`Lightning`, the sky's) is asked for by name too (R04): `Thunder: rumble` and `Thunder: crack`, their
  recipes `ThunderSound.RumbleSamples` and `ThunderSound.CrackSamples`, in the `Thunder` group.
- **A sound whose owner works out its loudness** (thunder, the whirlpool's roar) still has its place: `HeardFrom` (World,
  plain, `core/Tests.Faces/HeardFromTests`) puts it on the ear's side of the seam, with a near and a far so wide that
  `Voices.Fall` takes nothing off. `degreesWide` says how broad a piece of sky or sea it comes from (`HeardFrom.Lean`, as
  the source's `spatialBlend`): thunder a point under 1 km and 150 degrees from 8 km (`ThunderSound.DegreesWide`), from
  the middle of its bolt; the whirlpool as wide as its core looks, all round inside it.

## What plays

- `SeaSound`: wind, wash, water along the hull, rain, landings, the motor,
  each a loop of noise made from numbers; the mast's creak (at a mast strained
  past 55%, and in the first trip's gust, `../Land/CLAUDE.md`). It puts the dulling
  under water (`UnderEar`) and the meter on the listener.
- `WorldSound`:
  - each village fire (a crackle and a roar by its size, a third by day);
  - the forest island's waterfall (B151): its roar at the pool, heard to 1.4 km from its true way, and its stream's
    babble at the stream's nearest point (`Falls`, `../../../../docs/islands-and-land.md`);
  - the surf (B67, the user's ruling on B272: heard well before it is hit, from 200 to 700 m by the swell,
    from where the waves break): placed at the nearest water shallow enough to break the open sea's waves
    (`SurfHeard.BreaksUnder`: the sea cut by a reef's shelter, never under 0.5 m, so a reef's crest breaks even
    in a calm and its lagoon never does), looked for every 0.5 s along 120 bearings over every island's surf bed
    within reach (`SurfHeard.Nearest`, `Islands.BedsNear`); heard to `SurfHeard.Reach` (200 m in a calm to 700 m
    in a metre's swell), full within 200 m and falling half as steeply as one point does (a line of breakers),
    fading out past the reach; crashing and running out with the breaking waves' period there (`Surf.Behind`).
    `SurfHeardTests`; `node tools/measure/weather/fog.mjs reef`. **Sheltered in a great city (S03, the user: "it's
    like the only thing I can hear in the city"):** a laid city tells the world's sounds how many metres of its land
    lie between the ears and the breaking water (`Sounds.LandBetween`, `CityScene.LandBetween`: ground over the sea by
    `LandOver` 0.5 m, read every `ShelterStep` 4 m along the line), and the surf halves each `Sounds.ShelterHalves`
    (10 m) of land past `ShelterFrom` (15 m) (`Sounds.Shelter`, looked at with the breaking water every 0.5 s);
    the town in the caps the same (`CapTownGround.LandBetween`), and there a step sounds of earth or boards by the town's own ground (`TownWalk.GroundOr`); elsewhere nothing shelters it. `node tools/measure/sound/city-surf.mjs [--before]` (Mawas: the quay, 100 m in, the
    market, the wall, and the starting beach);
  - birds' cries from colonies within 260 m (`Colony.At`, each bird at moments
    from the seed and the clock, none roosting or sheltering); the colonies are
    those of the islands within 2.5 km of the ears (`WorldSound.ColoniesWithin`),
    which holds every bird: none flies over 1.65 km from its roost (`Colony.Far`;
    `CryTests`, B63).
- `DeedSound`:
  - this machine's player's footsteps (each 0.75 m walked, 1 m run): on a deck
    as aboard; on sand (`SandShare`, 0.7 as loud); on boards when 0.2 m over the island's ground; a jump's
    landing. On boards a soft wooden thump (95 Hz and 240 Hz, a 4 ms attack, B190, the user: "sound
    pretty bad"), and every fourth step (`DeedSound.Creaks`, a fixed choice, D2) a creak under it
    (`Step: creak`, a stick-slip at about 32 a second through a 520 Hz ring, `CreakShare` 0.35);
  - wading (B80, the user's playtest: the old step in the shallows "tinkled"):
    in water a step is a low swish and slosh (`Wade`, low-passed noise, no
    tones and no clicks), its clip by the depth (ankle under 0.3 m, knee
    under 0.7 m, waist), louder and lower the deeper (`WadeShallow` to
    `WadeDeep`);
  - into the water from a deck, a jump or a dive, and out of it onto a deck,
    with their bubbles and drips. A wave lifting a wader off its feet (deeper
    than `Sailor.swimDepth`, 1.25 m, for a moment) or a swimmer finding their
    feet is a deep slosh instead, at most once each 1.5 s (`WadeAgain`): it
    was "into" and "out of" the water with every wave, the tinkle;
  - a stroke each 1.1 m swum (under water quieter);
  - under water a low rumble and hum (70 Hz and 140 Hz) and one's own breath going out in bubbles
    (`Bubbles`), the first 1.4 s after going under, then each 2.8 to 4.2 s by a fixed list on the game
    clock (`Muffle.BreathAfter`). All three are in the voice group `Under`, so the meter can tell them from
    the world;
  - from the boat nearest the ears: its sail flapping while it is not pulling, filling,
    the rope that raises the sail as it is hauled (B190: rope sliding through hands, hand over hand once a
    second with a soft grab, over the cloth's rustle; `HalyardShare` 0.5; it was a rasp, half its energy over
    4 kHz), the oars' dip and pull each stroke (B190, the user: "just a hit sound": the dip a soft splash
    with a 12 ms attack and a few drops, the pull a wash; `OarLevel` 0.28, was 0.4; from the stroke as drawn,
    `BoatRowing.ShownStroke`, so a hurried passage splashes at the plain pace, B225), the anchor's splash and its line running;
  - the raft's free logs and mast thudding on sand, knocking on each other,
    splashing in.
- Voices of players: `NetVoice` (`../Net/CLAUDE.md`).

## Under water (B104, the user: "a dull, distant hum")

`UnderEar`, on the listener before the meter, takes all that reaches the ears (the world, a crew mate's
voice, one's own sounds) about 12 dB down and through a two-pole low-pass at 450 Hz while the head is
under (`Muffle`, a plain class with its tests in `Tests/MuffleTests`, also run by `dotnet test core`):

- under when `Sailor.Under` passes 0.25 m, back up only when it drops under 0.05 m, and held 0.35 s after
  each turn, so a swimmer at the surface (`Under` 0), a wave at the eyes or a diver held near the surface by
  the shallows never flicks it; 90% dulled within about 0.15 s going under, clear (under 5%) within about
  0.4 s coming up;
- the filter runs in `OnAudioFilterRead` on the audio thread, the gain and the cutoff moved sample by
  sample from one block to the next (no click), and above water it leaves the samples untouched;
- the meter's own mix dulls each voice group with the same filter (`Dulling`) at its own rate, so its
  numbers follow what is heard; one's own sounds under water are made louder to be heard through it.

## The meter (`SoundMeter`)

On the listener (put there by `SeaSound` with the dulling under water).

- Heard: the mix as sent to the speakers, RMS and peak over the last second
  of real time (`HeardDb`, `HeardPeakDb`), and `Record(path, seconds)` to a
  wav.
- Worked out, while `Measuring`: the voices mixed again on the game clock at
  the settings' own sound level (0.7) and the speakers' pan (-3 dB), so the
  scripted run's numbers are the same every run (`LevelDb`, `PeakDb`,
  `GroupsDb` each voice, `Playing()`).
- A test scene's sound: `BeginStretch`, `Stretch()`; the line the scripted run
  prints: its level, the quietest and loudest second, the peak, the loudest
  voice over the rest, and any voice 15 dB over the rest for two seconds or
  more. The scripted run's lines end with each test scene's sound.

## Check

`node tools/measure/sound/sound.mjs [levels] [voice] [alone] [wade] [record <folder>] [--seconds 10]`
(Play mode):

- the level at the ears worked out and heard at the starting island's beach
  standing and walking, the raft at the village by day and night, the open
  sea, the storm and under water, and each voice's level;
- `voice`: a still day, a fair day and a great storm with a crew mate's
  voice (a voice made from numbers at -18 dB, `Editor/SoundCheck.Speech`, a
  stand-in for one through Vivox; `SoundCheck.Speak(distance, horn)`) at 1,
  3, 8 and 20 m, and through the horn at 100 m too: a table of the voice's
  level and how far over the rest, and the rest with nobody speaking and
  with a crew mate speaking at 1 m (the same, but for the weather's own
  change from one stretch to the next);
- every sound alone at one metre at its loudest (`SoundCheck.Alone`);
- `wade`: wading along the starting island's shore ankle, knee and waist deep
  (`SoundCheck.Wade(depth)` finds the nearest ground that deep and walks along
  it), each voice's level, and the wading clips' level and spectrum
  (`SoundCheck.Bands`: energy above 4 kHz against below 1 kHz, and the shares
  above 4 kHz and from 1 to 4 kHz, where a tinkle sits);
- `under`: off the wreck beach (4 m of water, `SoundCheck.SwimAt`) and beside the raft in the storm,
  swimming at the surface and then under water: the level of all and of the world (all but the `Under`
  group), each recorded (`beach-above.wav`, `beach-under.wav`, `storm-above.wav`, `storm-under.wav`) with
  its spectrum; coming up (`surfacing.wav`, how soon the dulling clears, the largest jump between two
  samples, `SoundCheck.Jumps`); how often the dulling turned at the surface in the storm and diving off
  the raft (`SoundCheck.Watch`, `Watched`);
- `node tools/measure/sound/aboard-sounds.mjs <folder> [--m4a]` (B190): the deck's sounds alone as the game plays
  them (`SoundCheck.Aboard`): rowing, the sail hauled up and filling, steps on the deck then sand, as wav
  files with their level and bands, for a person to judge;
- ten seconds of the beach, wading knee deep and the storm as wav files, for
  a person to listen to, each with its level and spectrum
  (`SoundCheck.BandsOfWav`).

**The murmur of people talking (#1567):** `HumMade` (plain, `core/Tests.Sound/HumMadeTests`) hums a line (`Faces/Hums`: its notes, its mouth) from numbers:
folds that open and shut with jitter, five throat resonances sliding from vowel to vowel, a nose, half-shut lips, breath. The pitch leans on one word a
sentence, sinks through it and drops at its end, or climbs for a question. About 10 ms a line, on a worker. `HumsHeard` plays it from the speaker's mouth,
1.55 to 14 m (`HumRoom`), dulled behind something solid; for the one talked to (`Hums.TalkedTo`) the surf, wash, wind and leaves go 3 dB down; a next line cuts the last. Held by number to four real readers (pitch spread, pitch movement, share voiced, noise,
bands); no ear has judged it but the user's. `soundrender murmurs <folder>` writes the ten manners and three of home.

## Home and the towns lived in (`-ears`, brief 225; off by default, the user's ear decides)

What people are drawn doing is what is heard. Whoever draws a village or a city hands it over as an `ILivingPlace` (`Faces/Living.cs`; `City/Game/LivingVillage`,
`LivingCity`): who is near, where, what their hands are at (the act's name, or a town's trade), who has the word, and the place's things (a pot, a well, a quay, each home).

- **The rules** (`LivingHeard`, plain): the four loudest pairs of hands stroke by stroke, in bouts and rests; everybody else's work and all talk too far to follow as two beds, as loud
  as those people together are (`LivingBeds`: made of that town's own tools and of its own people saying its own lines); laughs, coughs, yawns, calls; cock, dogs, hens, insects by the
  hour, hushed before rain. All on the clock and the seed: two players hear the same stroke.
- **What each deed sounds like** is one table, `LivingDeeds`: a new act or trade is a row (or a word in `Like`), a town's own sound a row with its town. No two towns share theirs
  (`LivingHeardTests`).
- **People's murmur** is made one of three ways (`VoicesMade`, `-ears-voices 1`, `2`, `3`): the hum made from numbers, bettered (`HumMade.Bettered`); nonsense in runs of
  syllables from people who truly spoke gibberish, moved to the line's own melody (`SpokenNonsense`, `SpokenBits`); the hum's chest under the nonsense's mouth. 2 when no number is given.
  Not readings of books: cut into syllables they still gave whole words.
- **The clips**: `Resources/LivingSound`, all CC0 (`CREDITS.md`), 3.2 MB; a shared bank, the beds, one bank a town, only the nearest town's loaded. Made again by
  `tools/sound/living_cut.py` and `living_speech.py` from `docs/research/sound/living/living.json`.
- `LivingSound` is Unity's thin side. Renders with no Unity: `soundrender living <folder> <banks> home:new:16.95:180 town:new:chalk:19.5:30:lane people`. What was measured and what is
  still false: `../../../../../docs/research/sound/living/README.md`.

## Wind in the woods (#202)

On an island planted with `-island-plants`, `WorldSound.Wood` plays `WoodVoices`' four voices from `WoodRecipes`' loops
(24 s each, made on another thread the first time a crew comes near such an island; about 8 MB as floats), each as loud as
what grows within 40 m and the wind there make it, from where most of it stands. Nobody has judged them by ear.
`node tools/sound/sound.mjs render` writes them (`wood-*.wav`); `core/Tests.Sound/WoodRecipesTests`.

**The legends' (#1633, #1635):** `LegendRecipes`: the hush, the rush, the first bird, a drip, a breath, asked for by name
(`Legend: hush` and so on) at the moments of `LegendHeard`. Nobody has judged them by ear.

**What was new and silent (what one hears):** `HereRecipes` (four takes of each, none twice running), asked for by `Faces/HeardHere`: names, loudness, how
far each is heard, how late (a tread by the rock, all else by the air), and how much it matters when all 40 voices are busy (`VoiceRoom`: the least goes
first; a sound not named there matters as `Usual`, so nothing changed for the rest). When each is heard is plain and lies by what makes it:
`Legend/DinosaurVoices`, `Life/BirdsMurmur` (the birds' murmur, `WorldSound.Rookery`; it stops at the hush, the wind goes on), `Life/Ashore/AshoreHeard`,
`Crossing/AfloatHeard`, `IslandMaker/City/HomeVillage/HomeRuinHeard`, `City/Game/AboardHeard`, `People/ActsHeard`; `World/Uneven` gives moments never evenly
apart. `soundrender heard <folder> [levels] [-sound-2]` writes the page's sounds or how far each is heard; the page:
`../../../../../docs/design/studies/what-one-hears/listen.html`. Nobody has judged them by ear.
## A fresh scar (#1661)

`CliffRecipes`: `Cliff: crack`, `Cliff: pebble`, `Cliff: block` (names in `Faces/ScarHeard`), asked for by `Meteor/ScarsInPlay`. The crack is the warning and must stay
unlike anything else on a shore. Nobody has judged them by ear.

## The whale (#1502)

`WhaleRecipes`: the blow, the breath drawn, the tail's water, the old one's song and the same song as a raft's logs give it back. Asked for by name; names, loudness and
how late a sound comes are `Faces/WhaleHeard`. Nobody has judged them by ear. `soundrender` writes them (`whale-*.wav`), the blow at four distances.

## The sea by ear (`-ears`, brief 222)

Off by default, in `-all-new`; it brings `-sound-2` and `-sound-3` with it (`NewSounds.Ears`). Then `SeaSound` makes no wind, wash, hull or creak
of its own and `DeedSound` no flap or fill: `SeaByEarSound` (Unity, thin) reads the nearest boat and the sea 60 times a second at most into
`BoatFelt` and `SeaFelt`, `SeaByEar` says what is heard, `Voices` plays it where it comes from. Plain C#, the same in the core's renderer:

- `HullHeard`: eight places round the waterline; water that climbs a side strikes it (`Lap`, `Slap`, `Blow` by how fast it closes), water that leaves
  drains (`Suck`), on a calm night drips. A strike far weaker than that side's last ones is not heard (`StandsOut`).
- `TimbersHeard`: `Stick`, a part that holds by its grip and slips when its load has moved farther: lashings, mast, yard, block, steering oar, the
  ship's nine frames each a lag behind the one before; logs knock when they rack. Near breaking the mast creaks oftener and louder (`StrainSign`).
- `SailHeard`: silent while full, a flutter from 15 degrees of attack, cracks under it, one thump as it fills.
- `OpenSeaHeard`, `CrestsHeard`: four seas from four recordings and a still one that is nearly nothing; the wind less in a trough; a gust over the
  tops (45 m upwind), then in the rigging, then in the ears; a big wave heard from its side; crests from where the game's own waves break.
- What each plays, how loud and how far: `SeaTakes`; the pieces' lengths `SeaPieces` (written by the tool); `SeaBanks` keeps the takes. A new recording: `docs/research/sound/the-sea-by-ear.json`, then `python3 tools/sound/takes.py <it> . <recordings> <wavs> [bank]`.
- Hear it with no Unity: `soundrender sea-by-ear <folder> <wavs> <-sound-3's banks as WAVs> [only=8-gale]` sails the game's own raft and ship through
  eight places, each now, before and new. `core/Tests.Sound/SeaByEarTests`. The rounds, the numbers and what is unsure:
  `../../../../../docs/research/sound/the-sea-by-ear.md`. Nobody has heard it.

**The deep by ear (brief 336, nothing in the game plays it yet):** `DeepHearing` says what is left of each sound at a depth, an hour and a distance, `DeepRecipes` makes the sounds no free recording was found for, `ReefSpeaks`
the reef people's sayings as notes for `ReefHum`. `docs/design/cities/deep/sound.md` says what plays where; `node tools/deep-by-ear/rules.mjs` after a change to `DeepHearing`.

**The third note (`-the-third-note` beside `-the-deep`, briefs 351 and 390):** `ThirdVoices` runs its throats live on the listener (`ThirdPlayed`, put there after `UnderEar` by `ThirdListener`) from what the city tells `ThirdEar`; `ThirdTone` is one throat's wave. The rules are in `LandPlan/Deep` (`ThirdNote`, `ThirdNoteLeft`, `ThirdKeeping`, `ReefChord`, `DeepHearing`): the city may not use this module. `docs/design/studies/390-the-third-note-in-the-game/`; `node tools/third-note/rules.mjs` after a change to the sums.

**The wind in a gap (brief 427):** `GapRecipes.Note`, a low blown tone made at 90 Hz and played at each gap's own (`WindRound.Gap.Hz`, 46 to 165), the two loudest at the ears by `GapsHeard`, from `PlacesSound`; made only when some rock is laid for the wind. `core/Tests.Sound/GapRecipesTests`.

## A river (#1756, `-river-to-follow`)

`RiverRecipes` makes its four loops (riffle, fall, slack water, spring), the kingfisher's whistle and a plop; `RiverSound`, called by `WorldSound`, places them as `LandPlan/Rivers/RiverHeard` says and dulls each while the ground lies between. With no river raised it asks nothing. Nobody has heard it in Unity yet.
- **Sounds ready come one a picture (638):** `BankReader` takes what workers made by `MadeInTurn`; a sum over a bank (marks read, a loop unpacked) goes to `BankReader.Made`, never into the callback. Marks: `BankReader.Made`, `BankReader.Read`.
