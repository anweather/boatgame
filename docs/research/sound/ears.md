# Ears for those who cannot hear (brief 221)

Who makes our sounds cannot hear them. This is a machine that says what it hears, and where it may be believed.

```
node tools/sound/sound.mjs listen <wav or folder> [--ask "rain on a thatched roof"] [--as rain,surf]
node tools/sound/sound.mjs critic <folder> --out unity/Builds/sound/mine --title "My round 2"
node tools/sound/hear.mjs render                 # the ten places as files, as the game plays them today and with -ears
node tools/sound/hear.mjs fire                   # the page: stand by the fire and listen, walk, turn the head
node tools/sound/sound.mjs prove                 # hold the listener itself to the real recordings again
```

The first run makes a Python venv beside the clone (`sound-venv`) and fetches the models (2.3 GB, `sound-models`) and the real
recordings (`sound-refs/ears`); nothing of it is in the repository. A clip takes about 5 s, and none is listened to twice.

`--as` says which real sets it should lie near; without it the file's name does (`sea-`, `surf-`, `rain-`, `hull-` and so on, `ours` in
`ears.json`). The sets, the words asked and AudioSet's names for each: `ears.json`; the proof's numbers: `listener.json`.

## The three ears

| Model | What it says | Licence |
|---|---|---|
| PANNs Cnn14 (zenodo.org/records/3987831) | which of AudioSet's 527 sounds | code MIT, weights CC BY 4.0 |
| Audio Spectrogram Transformer (huggingface.co/MIT/ast-finetuned-audioset-10-10-0.4593) | the same, another way | BSD 3-Clause |
| CLAP, larger general (huggingface.co/laion/larger_clap_general) | how near a sound lies to any words | Apache 2.0 |

**The real recordings** are 130 clips in 14 sets, each released CC0 on freesound and published in FSD50K (`ears.json` has each one's
number: freesound.org/s/ and the number). T181's own recordings lie on the machine that made them; freesound turns this one away.
Who made each: `ears-credits.md`. Everything, real and ours, is heard at the game's 22,050 Hz, or the machine would tell ours by its missing highs.

## Where it can be trusted

Each real recording was left out in turn and named by the rest; each known bad was made from a real one.

| Asked | Right | Trust it |
|---|---|---|
| Which of the 14 sets does a real recording lie nearest? | CLAP 78%, transformer 75%, Cnn14 74% (chance 7%) | Yes, but rain and rain on a roof, a stream and a waterfall, lapping and surf change places |
| Do the two taggers name it in their first three? | 79% and 72% | Yes for water, rain, thunder, a crowd, a tap. **No for wind (9%)**; half the time for leaves and for steps on wood |
| Do the words call a real recording "static", "a machine" or the like? | never for lapping, roof, fire, steps; 9 to 14% for surf, rain, stream, leaves, night, thunder | **No for wind (64%) and a waterfall (55%)**: the critic says nothing of it there |
| Is it alive (a judge that never met that kind of sound)? | tells the same spectrum with no life 97%, bubbles laid on 94%, a 4 s loop 85% (a coin: 50%) | Yes, but **not for a waterfall**. A real one is called alive 76% of the time |
| The same, a fault it never met | 92%, 85%, 68% | A new kind of fault may pass |
| Is a real recording known for its place, of 12? | first 67%, in the first three 89% | The rank, not the number. Only seven of the twelve places had real recordings to try |

**Against what the user has said:** E1335's bubbles, heard as wrong: the stream, the surf and the waterfall lie outside their real sets
and 2 to 24% alive, **but its sea passes** (0.5 of the reach, 58 to 67% alive). Bad water in the open sea is what it cannot be trusted
with. The steps on boards ("sound pretty bad") it takes for a drum machine. That is all there is of the user's ear so far: no
answers were in yet, so how often it chooses as the user does is not known.

**The three generations** (share of its real set's reach, over 1 is outside; how alive):

| Sound | Today | `-sound-2` | `-sound-3` |
|---|---|---|---|
| sea, breeze | 0.73, 56% | 0.73, 70% | **0.50, 87%** |
| surf, calm | 1.67, 56% | 0.61, 82% | **0.44, 94%** |
| rain, heavy | 1.07, 33% | 1.04, 32% | **0.34, 90%** |
| stream | 2.96, 32% | 1.83, 11% | **0.48, 46%** |
| waterfall | 0.83, 2% | 0.62, 13% | **0.50, 20%** |
| wind, gale | 0.97, 35% | **0.68**, 48% | 0.73, **87%** |
| fire | 1.30, 32% | 1.25, 17% | **0.91, 87%** |

A warning with it: `-sound-3` is cut from freesound's recordings, and the models have probably heard freesound (CLAP and FSD50K both come from it).
Real recordings may look better to them than they should; ours made from numbers get no such help.

**Not proved at all:** short sounds alone (a splash, a knock, an oar): only steps on wood and thunder had real sets. Whether a mix
is pleasant, too loud, tiring or dull: no machine here says that.

## How to read the critic

Worst first; the weight only orders the list. A thing measured from the wave (a hum, a repeat, a hole, "the rain lies 17 dB under the
surf") is a fact; a thing a model says is a hint, by the table above. Work on the whole set, render again, and look at what moved.

## The bench

`node tools/sound/hear.mjs [place]`. The page asks a small .NET program, five or more times a second, what the ears hear; it answers by the game's
own files (`SeaRecipes`, `SurfHeard`, `WoodVoices`, `ThunderSound`, `DeedRecipes`, `TownHearing`), so no rule is written twice and none is turned
into JavaScript (the recipes are loops over millions of samples; the turner of #1684 was made for steps). Keep writes a level into
`Sound/EarLevels.cs`; it plays in the game under `-ears`. After changing any other C# file, start the bench again (about 30 s).

- A new voice under `-ears` is heard on the bench once it has a line in `tools/sound/Bench/Hearing.cs`, which puts the rules to use as `SeaSound`,
  `WorldSound` and `TownSound` do: a second hand-written copy of those three, to be kept in step.
- What stands where, the weather and how hard the mast is worked are chosen in `Places.cs`; terns cry from made-up spots near the beach.
- The town's rules and clips come from `feature/one-set-of-rules`, without its caps and rooms: nothing sounds from a cap or behind a wall, and
  they play in every version, since their own switch is `-town-sound`. No birds but the terns, no voices, no water slapping a hull: the game has none.
- The levels were never held against Unity's own meter.
