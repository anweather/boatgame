# #1322: a shark's fin cutting the surface

**The question:** would a shark that comes up with its fin and tail tip cutting the surface, and whose strike throws a
splash, let a crew see from the deck that a shark is there before anyone goes in the water?

**Verdict: take it, but the shark must be moved first.** From the ship the fin is in sight 87% of the time or more out to
100 m in a strong wind's sea. From the raft it is good to 60 m, and at 100 m in a fresh wind. It is dark, upright and
slow where the waves are none of these. But the issue builds on a hunt that never happens: **no shark in the game ever
strikes**. Raising today's shark on its strikes would show nothing.

## What was found first: the shark never hunts

`Shoal.Of` puts the shark 40 m outside its island's square, and `Shoal.Striking` looks for prey within 30 m of that. Over 167
islands of three worlds there are 67 sharks. The nearest prey to any is 145 m off, 280 m in the middle case. **0 of 67 ever
strike.** The same test finds all 247 packs of jacks striking, so the test is sound. Today the shark circles alone, far
from the reef, for ever.

The trial (`FinTrial.cs`) puts its home 25 m outside its island's nearest bait school, about as the jacks have theirs.

The home has moved in the game since (#1617, `SharkPlace`), so the program's census no longer finds 0 of 67.

## What was built

`core/Experiments/E1322/` (`dotnet run -c Release --project core/Experiments/E1322 -- <folder>`): the shark's
rising from the seed and the clock alone (D2, D14): up on every run in to a strike, and for up to three tenths of its
time between while its bait is within 3.5 m of the top. The fin is the game's own shape, on the game's own waves.

## What was measured

**How often it shows, once moved:** the fin is up 25% of the time (13 to 41% by island), 7.5 times in ten minutes. The longest
wait in an hour is 89 s in the middle case, 155 s at worst. A crew that looks for three minutes sees it.

**How much of it the waves leave:** the share of the time 3 pixels or more of its height show on a 1080 line screen, its
height then, and the longest it is hidden. The fin stands 0.56 m out of the water. Eyes are 1.9 m over the water on the raft
(its deck taken as 0.3 m up) and 6.7 m at the ship's wheel.

| wind | from | 30 m | 60 m | 100 m |
|---|---|---|---|---|
| light | raft | 100%, 17 px | 100%, 8 px | 95%, 5 px, 2 s |
| light | ship | 100%, 17 px | 100%, 9 px | 100%, 5 px |
| fresh | raft | 99%, 16 px | 92%, 8 px, 2 s | 69%, 5 px, 6 s |
| fresh | ship | 100%, 17 px | 100%, 9 px | 97%, 5 px, 2 s |
| strong | raft | 90%, 16 px, 2 s | 70%, 8 px, 6 s | **46%, 5 px, 19 s** |
| strong | ship | 100%, 17 px | 97%, 9 px, 2 s | 87%, 5 px, 3 s |

- On a 720 line screen the heights are two thirds of these: 100 m is about the limit there.
- **The shark must ride the waves.** Kept at one level under the mean sea, as fish are now, its fin is swallowed and thrown
  clear by turns (the raft at 60 m in a fresh wind: 83% instead of 92%, twice as long hidden).
- **Fin or crest?** The fin keeps one speed and one line at 1.65 m/s; crests go 4.5 to 8.7 m/s. In the pictures nothing on the sea is as dark.
  They have no foam or spray, which the game's sea does from a strong wind, so that is still to be seen.
- **The splash** at the strike, 2 m high, is 62, 31 and 19 pixels: it carries further than the fin.
- The tail's tip shows at 30 m and is a pixel or two at 60 m. Two marks in line say "shark" only close by.
- **Past about 100 m it can't show at all:** the game draws no fish further than that from the eye.

`fin.jpg`: columns 30, 60 and 100 m, each shown at twice its size on a 1080 line screen. Rows: the raft in a fresh wind at noon, the
same in low sun, the raft in a strong wind; the ship fresh, strong, and strong with the splash. Low sun does not hide it: it
stands black against the glow. The colours are a simple sky and sea, not the game's. No photographs were to hand to set beside them.

(`1162-swimmer-tiring` took the wheel's eye as 3.8 m over the water; that is over the ship's middle, whose waterline is
2.9 m lower. It is 6.7 m. That doesn't change its verdict, which rests on sizes in pixels.)

## What it would cost

Small. Moving the shark's home and its rising are a few lines in `Shoal`, with tests; riding the waves is one height asked of the sea
each frame; nothing is sent between players. The splash and the wake are the work. The move changes where every world's sharks
are, on purpose.

## What a builder with Unity must still do

1. Move the shark's home beside its bait, with a test that every shark whose island has bait strikes. This is worth doing
   alone, as a fault. Check the bed there is deep enough for its 6 m.
2. The rising, behind a flag, the shark riding the waves while it is up; the splash and the fin's small wake.
3. Pictures from the raft and the ship at 30, 60 and 100 m in the game's own light and foam, beside photographs. A
   strong wind from the raft is the hard case.
4. The play: does a crew that has seen the fin choose not to swim there?

Telling it from a dolphin was not tried: there are none yet.
