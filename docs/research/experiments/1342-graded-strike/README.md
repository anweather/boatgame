# #1342: a lightning strike's harm by the mast's charge and its sail

**Verdict: needs Unity to tell.** The numbers half works. If a strike's harm is the mast's charge times the share
of the odds its sail leaves, taking sail in moves every strike out of the split band at a usual storm's heart.
Today about 3 strikes in 4 split the ship's main mast; furled, none do (they crack it, or only scorch it with the
glow held, #1343). A strike still costs something, so furling pays even when the mast is struck. The issue's fail
test is whether the scorched and cracked masts can be told apart from the deck at a glance. That is a look, and
only Unity can show it.

## The question

Issue #1342, after GMTK's "The Two Types of Random": would a strike's harm grow with the mast's charge and the sail
it carries? It would be a scorched masthead and singed sail at a low charge or with the sail furled, a cracked mast
between, and a split mast only at a high charge under full sail. Today (`MastLightning.Settle`) every strike splits
the tallest whole mast, whatever the crew did.

## What was built

`core/Experiments/E1342/`, its own console program; it reads the core and changes nothing.

- `StrikeHarmTrial`: a strike's harm is `charge x MastLightning.TakenIn(set)`, the same number as the glow's sign.
  Under a third: **scorched** (a black masthead, the sail's head singed). A third to two thirds: **cracked** (the
  sail sets at most half, reefed, until mended). Two thirds and over: **split**, as today. It checks the bands on
  start (a full sail at a charge of 1 splits, furled it cracks; held and furled it is scorched; the raft at 0.41
  cracks, furled it is scorched).
- The ship in 10,000 three-hour sessions of storms crossing her (49 minutes of every hour, the charge rising from
  nothing at the edge to the heart's and back by `MastLightning`'s own falloff), through the game's `ChanceBook`
  and `MastLightning.Sign`. This is the storm #1343 used. The glow was run as built and held (`-glow-held`). The
  crew sailed full, half, furled from the glow on, or furled all storm. The harm is read from the charge when the
  strike lands.

Run: `dotnet run -c Release --project core/Experiments/E1342 -- 10000 docs/research/experiments/1342-graded-strike`

## What was measured

All rows: [numbers.md](numbers.md). The ship's main mast where a great storm flashes half its most (charge 1 at
its heart):

| glow | crew | strikes a session | scorched | cracked | split |
|---|---|---|---|---|---|
| as built | full sail | 1.02 | 8% | 21% | **72%** |
| as built | furled from the glow | 0.52 | 29% | 71% | **0%** |
| held (#1343) | full sail | 2.07 | 3% | 17% | **80%** |
| held (#1343) | half sail | 1.50 | 12% | 88% | 0% |
| held (#1343) | furled from the glow | 0.61 | 100% | 0% | **0%** |

![Each case's strikes by band](harm-by-band.png)

- **Furling moves the strikes out of the split band** at charges up to 1, as built and held. Splits a 3-hour
  session at charge 1 go from 0.73 to 0 (as built) and from 1.66 to 0 (held). With the glow held, a furled crew's
  strikes only scorch.
- **At the most (charge 2) as built, furling does not help the harm**: 91% still split, because the furled odds as
  built keep a half, and half of 2 is over two thirds. Held (a fifth kept), furled at 2 gives 34% scorched and 66%
  cracked. So the graded harm and #1343's held glow fit together: held, furling always pays twice, in the odds and
  in the harm.
- **The raft** (her mast's charge 0.41 in a great storm's heart) is never split under this rule. Full sail cracks
  it 77 to 82% of the time; furled it is scorched. Today any strike splits it. If the raft should still be able to
  lose her mast, the bands need setting by the boat, or by the mast's height and not the charge alone.
- A cracked mast that sets only half sail is a new state for `Sail`, between whole and split. It needs a mend at the
  village like the split one.

![The three harms, drawn](three-harms.png)

The drawing is a sketch, made outside Unity: a black masthead and singed head (scorched), a crack down the mast
under a reefed sail (cracked), the top broken off and the sail down (split). Whether the scorched and cracked masts
read at a glance from the deck, in a storm's dark and rain, can't be judged from a sketch.

## Verdict

**Needs Unity to tell.** The rule is plain C#, draws nothing (D2/D23: the harm is a sum of the charge and the sail,
the strike itself still the one chance moment), and does what the issue asks. Furling moves the strikes out of the
split band. The look decides it: if a Unity builder can't make the scorched and cracked masts read as lesser harm
from the deck, keep today's split, and only the odds pay for furling.

**For a Unity builder:**
- Draw the three harms on the ship's and the raft's masts: a scorched masthead and singed sail head, a cracked mast
  with its sail reefed, and today's split. Put them side by side from the deck in a storm's light, and in the rain.
- If they read, the real task in the core is: `MastLightning.Settle` takes the harm from `charge x TakenIn(set)`,
  `Sail` gets a cracked state (it sets at most half until mended), and the scorch is a mark on the mast's patches.
  Add tests for the three bands, and the user rules on the raft (above).
