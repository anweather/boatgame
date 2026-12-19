# #1341: do the chance moments' signs come true often enough to be believed?

**Verdict: only the freak wave's sign is believable as built.** Most glows on the mast come to nothing: 88% at a
storm's usual charge, and a crew in a long storm can see ten or more in a row. A bag (`-chance-bag`, off by default)
does not mend the glow. Before or alongside any bag, the glow wants fewer, surer signs. The bag does mend the bite:
without it, 81% of 3-hour sessions see more than three twitches in a row with no bite. The frayed line depends on how
long the crew keeps it hauled hard, and easing it is the crew's answer, as it should be. This is the curator's choice.

The bar the issue set: under half of signs pass harmless, and no session sees more than three harmless in a row.

| sign (as built) | signs that strike | longest harmless run in 3 hours, median / most | sessions with over 3 harmless in a row | passes the bar |
|---|---|---|---|---|
| a glow, charge 1 (the ship's mast where a great storm flashes half its most), sail set | 12% | 10 / 18 | 100% | no |
| the same, sail furled | 6% | 14 / 18 | 100% | no |
| a glow, charge 2 (the most), sail set | 24% | 7 / 18 | 94% | no |
| a frayed line at three quarters' load, hauled 60 s then eased | 23% | 7 / 18 | 95% | no |
| the same, hauled 3 minutes then eased | 57% | 3 / 13 | 24% | nearly |
| a freak wave, a great storm's sea | 88 to 92% | 0 / 3 | 0% | yes |
| a twitch on the line, an ordinary fish | 33% | 5 / 18 | 81% | no |
| a twitch, a big fish (1.5) | 50% | 3 / 13 | 44% | no |

## How it was measured

`dotnet run -c Release --project core/Experiments/E1341 -- 10000` (8 s) drives the game's own `ChanceBook` over
10,000 seeds. Each seed is one 3-hour session at one place, with one kind's sign held as in play, the book's 5 s ticks
and its 10-minute gap between moments. Every row is in [numbers.md](numbers.md).

- **The glow:** St Elmo's fire glows in a 20 s spell of the clock when the seed lights it (`MastLightning.GlowsIn`,
  6 in 10). A glow begins a moment, and the moment passes when a spell goes dark. So a glow lasts 40 s on the median,
  about seven draws. Charges 0.41 (the raft's mast in a great storm's heart), 1 and 2, with the sail set or furled
  (`TakenIn`: furled, half the odds).
- **The frayed line:** load 0.6, 0.75 or 1 of its strength, hauled hard for 60 s or 3 minutes, then eased as long. The
  line is taken as frayed throughout. In play, a line that parted is knotted and must fray again (10 minutes at full
  load), so this overstates its signs a little.
- **The freak wave:** a great storm's sea (level 4.9 or 5.9) for 49 minutes of each hour, never twice within the hour
  (`FreakWaves.Hour`).
- **The bite:** a twitch every time the book is free, one draw 6 s in (`ChanceRule.Bite`, 1 in 3 at an ordinary fish,
  1 in 2 at the biggest).

A 3-hour storm is longer than any real one: the greatest storm round home is overhead 49 minutes. In 49 minutes a crew
sees about five glows at charge 1, and the mast is struck in about half of such storms. The runs above are the long-session
worst case the issue asked for.

## Why the glow's sign fails, and why a bag cannot mend it

The glow is short. Its odds are 1 in 6 a minute at charge 1, and it lasts about 40 s before a dark spell ends it, so
each glow has about a one-in-eight chance. That is the design as written (D23, B290), not a fault in the sums. The
sign is "this storm can strike the mast", but each 40 s glow is counted as a sign of its own, so the crew sees many
signs to each strike.

A bag raises the odds after each harmless glow, and it is held to the same strikes a session. With each harmless glow
adding its whole start again (`ChanceBag.Lightning`, a start of 0.23 of today's), the median longest run falls from 10
to 8, and the worst session still sees 18 in a row. Doubling the rise (numbers.md) still leaves 8. The run is short of draws, not of odds:
a 40 s glow has seven draws, so the odds after ten harmless glows are still under one in two.

What would make the glow believable (for the curator):

1. **One sign a storm, not a glow.** Let the moment wait while the storm's charge holds, not end with each dark spell,
   as the freak wave does. Then the sign is "the mast glows in this storm", and its odds are the storm's share struck
   (about half at charge 1). The glow still comes and goes as its look.
2. **Or fewer, surer glows:** light fewer spells (`GlowsShare` 0.6 to about 0.15) and raise the odds a minute to match,
   so each glow is a real warning.

Either keeps the strikes as they are and the crew's answer, furling the sail, which halves them. Furled, today's
glows strike 6% against 12% set.

## The bag (`-chance-bag`, off by default)

`ChanceBag` (World): each sign of a kind that passes harmless raises that kind's next odds by its start again
(`Times = lower * (1 + harmless)`), and a strike starts the count over. The start (`lower`) of each kind is found by
bisection so that a session sees the same strikes as today on its main case. Off, every draw is today's to the bit
(`core/Tests.Save/ChanceBagTests.cs`). The bite's count is ready to turn on: it is in `ChanceShared.bitesHarmless`, sent to every crew member's book with
the chance message, and saved (version 31). A crew member's book settles every bite as the host's does, with the
same count (`ChanceBagTests.TheBitesCountTravelsToTheCrewAndComesBackFromASave`). The other kinds' counts are the
book's own, neither shared nor saved.

| sign, from the bag | signs that strike | longest harmless run, median / most | over 3 in a row |
|---|---|---|---|
| a glow, charge 1, sail set | 12% | 8 / 18 | 100% |
| a frayed line, 0.75, hauled 60 s | 23% | 5 / 10 | 93% |
| the same, hauled 3 minutes | 40% | 3 / 7 | 24% |
| a twitch, an ordinary fish | 33% | 4 / 6 | 54% |
| a twitch, a big fish | 42% | 3 / 4 | 5% |
| a freak wave | 88 to 92% | 0 / 1 | 0% |

- **For the bite it works:** the worst session's run falls from 18 harmless twitches to 6, with the same bites.
- **The frayed line's worst run halves** (18 to 10), but its median moves little: like the glow, a 60 s haul has only
  12 draws.
- **The freak wave needs no bag.**

The odds stay readable (D23): each harmless sign makes the next a known step likelier, and a crew could learn it as
"the more often it has threatened, the nearer it is".

## What is left

- The curator's choice: the glow's sign as one sign a storm (or fewer, surer glows); the bag for the bite; whether the
  frayed line's sign should hold until the line is eased below half its load (it does now) or be counted once a fray.
- Nothing here ran in Unity; the PC was lent. The switch is off, and today's draws are unchanged.
