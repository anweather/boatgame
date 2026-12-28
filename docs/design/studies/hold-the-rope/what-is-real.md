# What is real in it: a body of 60 kg on a rope over an edge of wood

The sums behind `unity/Assets/Boat/Scripts/Games/HeldRope.cs` and `RopeRound.cs`. **Read** means the number stands in the source; **ours** means we chose it, and why.

## What reaches the hands

She weighs 60 kg, so she hangs with 60 × 9.81 = **589 N**. The rope bends over the beam's edge, a quarter turn, and wood takes its share of the pull by the capstan's rule, T1 / T2 = e^(μθ) (read: Samson).

| Turn | Share left | In the hands |
|---|---|---|
| over the beam's edge, a quarter turn (1.57 rad) | e^(-0.4 × 1.57) = 0.53 | **314 N**, as a load of 32 kg |
| and a quarter turn round the post | 0.28 | 168 N |
| and half a turn round the post | 0.15 | 90 N: one hand would nearly do |
| and a whole turn round the post | 0.04 | 25 N |

μ = 0.4 is the low end of 0.4 to 0.7 for hemp on wood (read: Engineers Edge; the Engineering Toolbox has 0.5 for clean and dry). Low, because it drips there.

## What hands hold

- One gloved hand round an 11 mm rope that runs holds about 210 N on average (read, second hand: Mauthner 1994, 47 lbf), and 74 to 368 N in other tests (read: Springer 2013).
- **Ours:** two bare hands round a thick rope of three strands hold 480 N, 240 each. We found no measured number for two hands.
- **Ours:** a hand that lets the rope run through it drags with 100 N.

So two hands hold her, with a third to spare, and one does not. That is the whole game.

## What feet hold

**All ours**, for a person of 70 kg; no test of a body belay with numbers for the stance was found. Upright one is pulled over: 160 N. Leaning back the boards' friction decides: 355 N, about half one's weight. Sitting with the feet
against the kerb: 900 N. A climbers' forum says the same in words: a standing belayer topples when the pull is outward, a sitting one with braced feet does far better.

She leans out on the rope with 190 N, so whoever stands upright slides then already, slowly, and has time to find out what to do about it. When she falls it is too late to learn it.

## What burns

Rubbing gives force × way. Half of it goes into the skin, half into the rope (ours). A deep burn begins at about 5 J a square centimetre (from memory: Stoll's curve for a second; not looked up again), and a rope touches some 20 cm² of a palm,
so a hand has had enough at **200 J**. Two metres through one hand at 100 N are half of that. A sore hand holds up to a third less (ours).

## How far she falls

First her own height to the waist, for nothing: nobody can hold that back. Then the slack. Then what runs through the hands and what one's feet give. By the tests:

| Slack | Braced | Below the beam |
|---|---|---|
| 0.2 m | yes | 0.7 m |
| 0.3 m | no | 1.8 m, and one is dragged to the kerb |
| 1.1 m | yes | 1.9 m |
| 0.3 m, the second hand closes a third of a second late | yes | 1.0 m |
| 0.3 m, the second hand never closes | yes | 4.7 m: the second line |

The stretch is ours: the rope alone would be stiffer (manila gives 6% only when it breaks; read: NSW); the arms and shoulders give too.

## One tug, two tugs

Tended divers have the same: one pull is stop or "are you all right", two are "give me slack" (read: the US Navy's diving manual). The Tied had it before them.

## Sources

- Samson, the coefficient of friction: https://www.samsonrope.com/docs/default-source/technical-bulletins/tb_coeffecient_of_friction.pdf
- Engineers Edge: https://engineersedge.com/coeffients_of_friction.htm · Engineering Toolbox: https://engineeringtoolbox.com/friction-coefficients-d_778.html
- Mauthner's numbers as a caving paper gives them: https://verticalsection.caves.org/nh/49/bottblay.html · Springer 2013: https://link.springer.com/article/10.1007/s12283-013-0147-6
- The stance: https://cascadeclimbers.com/forum/topic/9974-the-body-as-anchor-belay-poll/?page=2
- Fibre rope: https://www.nsw.gov.au/employment/dogging-and-rigging/guide/part-1-general-rigging-principles/lifting-equipment/fibre-rope-and-slings/construction-fibre-rope
- Line signals: https://navydiving.tpub.com/NavyDiving/css/Dive_Man_ChangeA_227.htm

All read as a web search quoted them, not page by page.
