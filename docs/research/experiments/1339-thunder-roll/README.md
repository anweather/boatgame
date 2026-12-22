# Thunder that builds and rolls (#1339)

**The question:** would thunder that builds over 0.5 to 2 s and rolls in lumps for 8 to 15 s, its low end stronger and
its crack weaker the farther the strike, sound like real thunder?

**What was built:** `core/Experiments/E1339` (`ThunderTrial.cs`), outside the game. The roll is made from the bolt
itself, not from a drawn envelope: a crooked channel from the ground 3.5 to 5 km up and 3 to 7 km along the cloud, with
a few side branches, every bend from the strike's seed (`Seeded`, D2). Each 4 m of it sends a short N-shaped pressure
wave that reaches the ear after its own distance over 343 m/s, along three or four return strokes 40 to 90 ms apart.
Where the channel runs across the line of sight many waves arrive together and the roll swells into a lump; each wave
is dulled by the air it crossed (200 Hz plus 8 kHz falling by e every 1.5 km); from past 2 km the bottom of the channel
is hidden by the sound bending upward (up to 6 degrees above the ground at 8 km), so far thunder builds later and
duller. The same program renders the game's thunder now and behind `-sound-2` (E1338's six rolls), two strikes 24 s
apart at 1, 3 and 8 km, at the game's loudness (the new clips scaled to `-sound-2`'s first 10 s).

```sh
dotnet run --project core/Experiments/E1339 -- unity/Builds/sound/sounds2
```

## What was measured

Build: from 20 dB under the loudest to the loudest (a 0.25 s smoothed loudness); roll: until 30 dB under; lumps: rises
of 3 dB or more after a dip of 3 dB; swing: 90th less 10th percentile of the loudness; bands from a plain FFT (the same
within a point as `tools/sound/picture.py`).

| | Builds | Rolls | Lumps | Swing | Middle | 100 Hz-1 kHz | Under 100 Hz |
|---|---|---|---|---|---|---|---|
| Now, any distance | 0.55 s | 7.9 s | 6 | 23 dB | 87 to 146 Hz | 26% | 73% |
| `-sound-2`, 1 km | 0.5 to 0.7 s | 10 s | 4 to 5 | 24 dB | 471 to 483 Hz | 80% | 12 to 13% |
| `-sound-2`, 3 km | 0.85 to 1.05 s | 11.5 s | 4 to 5 | 22 dB | 343 to 345 Hz | 80% | 16% |
| `-sound-2`, 8 km | 1.55 to 2.1 s | 15 s | 5 | 23 dB | 207 Hz | 70% | 28% |
| **New, 1 km** | 1.05 to 1.4 s | 12 to 14 s | 8 | 13 to 14 dB | 348 to 369 Hz | 90% | 5% |
| **New, 3 km** | 1.05 to 2.2 s | 12.5 to 13 s | 10 to 12 | 16 dB | 217 to 221 Hz | 88 to 90% | 9 to 11% |
| **New, 8 km** | 2.75 to 3.85 s | 6.6 to 9 s | 3 to 7 | 12 to 13 dB | 141 to 143 Hz | 72% | 28% |
| Real (T179's two) | 0.8 and 9.6 s | | | 18 and 24 dB | 446 (near), 152 (far) Hz | 84%, 51% | 7%, 42% |

- Against the issue's marks: every new strike builds within 1 to 4 s (the issue's 0.5 to 2 s near, later far, as real
  far thunder does), rolls in three or more lumps, and keeps 72 to 90% in 100 Hz to 1 kHz (over 40%).
- Against the real recordings: the near one's middle is 360 Hz (real 446), the far one's 141 Hz (real 152): closer
  than `-sound-2` at both ends (483 and 207). The far one is 28% under 100 Hz (real 42%).
- **Worse than `-sound-2`:** it swings only 12 to 16 dB (real 18 to 24, `-sound-2` 22 to 24): the roll is steadier
  between lumps than a real one; and the far roll is shorter (7 to 9 s against 15 s), because the hidden bottom of the
  channel leaves only the cloud's part.
- Today's thunder counts 6 "lumps" too: its rumble wobbles in loudness, but it hits at full at once (0.55 s) and is
  three quarters under 100 Hz, where the ear hears little.

## Verdict

**Needs the ear, then Unity.** By the numbers it is the nearest yet to the two real thunders in brightness and in how
far thunder builds slower and duller, and it ties the roll to the bolt that was seen (the game has a forked bolt behind
`-bolt-forked`, #1533: the same channel could make both). Its fault is a smaller swing than real thunder. Listen at
`../sounds-listen/listen.html#1339`.

**If taken, the real task:** move `ThunderTrial` into `Sky/ThunderSound` behind its switch, its channel from the strike
the sky already places (or the drawn bolt's own points), made per strike on a worker (about 3,000 to 5,000 pieces, a
22 s clip: a few tens of ms in .NET), played at the strike's distance as today; widen the swing (fewer, stronger
lumps); hold it in `core/Tests.Sky/ThunderSoundTests` (builds, lumps, bands by distance); the user listens in the game
in a storm.
