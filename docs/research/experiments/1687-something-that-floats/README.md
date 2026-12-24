# #1687: something that floats, thrown to a mate

**The question:** would something that floats, thrown to a mate in the water and held on to, keep them from being lost until the
boat is back?

**The answer: don't take it as asked.** It keeps them from being lost, but it does not bring them back, and the bar was half
of today's losses aboard again within five minutes. By raft none are; by ship 9 in 100. A friend who takes the **oars at
once** does more for a raft than any float. On the **ship** a float is the only thing that keeps anyone at all, so it is
worth having there once she can be stopped beside a swimmer. **Build first: a ship that can be stopped beside a swimmer.**

## The table that matters

In a hundred falls: a thousand places, a fresh breeze, a strong wind and a gale, the friend acting after 2, 5, 10 or 20 seconds:

| The friend aboard | Lost | Aboard in 5 min | Still in the water at 5 min | Middle time till aboard |
|---|---|---|---|---|
| **raft**: lets the sail down and waits | 78 | 0 | 22 | none |
| **raft**: rows back | **33** (every gale) | **67** | 0 | 48 s |
| **raft**: throws the float, rows back | 5 | **67** | 28 (gales) | 78 s |
| **ship**: rows back | **100** | 0 | 0 | none |
| **ship**: throws the float, rows back | 22 | **7** | 71 | 3 min 44 s |

The lost wake on a beach and by #1662's search are together again after about 35 minutes by raft and 18 by ship (the middle ones).

| Lost in a hundred, the boat rowed back | Fresh | Strong | Gale |
|---|---|---|---|
| raft, nothing thrown | 0 | 0 | 100 |
| raft, float after 2, 5, 10 / 20 s | 0 / 0 | 0 / 0 | 0 / 65 |
| ship, nothing thrown | 100 | 100 | 100 |
| ship, float after 2, 5, 10 / 20 s | 0 / 66 | 0 / 100 | 0 / 100 |

- **Ten seconds is the limit.** Later, the float lands too far from the mate to be swum to before the 90 seconds are up.
- **The raft rowed back needs no float.** One person at the oars makes 2.4 m/s straight into a fresh breeze and 1.9 into a
  strong wind. (#1662 guessed 0.67; its rowed row is too gloomy.) Back **by sail** she gets there in a fresh breeze and not in a strong wind.
- **Letting the sail down is the trap.** She still drifts at 1.0 m/s in a fresh breeze and 2.6 in a strong wind; a swimmer makes 1.2.
- **In a gale nothing brings the raft back.** She is 840 m off after five minutes, and a head in the water shows at 86 m, a
  float at 138. Holding on for ever would be worse than waking on a beach.
- **The ship comes back, but past.** In fresh and strong winds she comes within 25 m of the mate in 49 and 61 falls of a
  hundred, after about three minutes, still moving, and swings out to 100 m again.
- **A line is no help.** It pulls taut while the boat still runs at 3 m/s or more, and slips from the hand: lost as often as with
  nothing. With a grip that never slips, 67 in 100 are still lost in a gale by raft, and 55 to 67 by ship.

## What could it be?

Weight hardly matters on the raft (up to 8 kg the same); from the ship 3.5 kg or more loses 11 to 27 in 100 in a strong wind or
a gale. About 5 kg of lift holds a person up. Thrown its hardest:

| | Weight | From the raft | From the ship | Lift, about |
|---|---|---|---|---|
| **a gourd, stopped and corded** | 1 kg | 31 m | 36 m | 7 kg |
| a cork-wood ring | 1.5 kg | 21 m | 26 m | 8 kg |
| a torch; a boat hook; an oar | 1.2; 2; 3.5 kg | 26; 16; about 10 m | 31; 20; about 14 m | 1; 2; 3 kg |
| a bundle of flax, dry | 8 kg | 5 m | 8 m | 7 kg till it soaks |
| a rolled sail | 10 kg | 4 m | 7 m | none, wet |
| a raft log, a timber | over 200 kg | 1 m | 1 m | plenty, not to be thrown |

So: **a gourd.** The village's people already have them for water; the raft has nothing of her own that would do.

## The least that would make it a thing two friends do

- **Aboard:** a gourd on a cord hangs by the steering place. A hand takes it, the other, empty, winds up, the hand opens: today's
  throw, no new button (D7). It costs the hand on the tiller, and that is the choice.
- **In the water:** the gourd bobs pale on the waves; a hand closes on it as on a boat's side. The dark at the edges draws
  back and they can shout. It holds for five minutes, then the count goes on as now, so
  a gale's fall still ends on a beach.
- **Asked for by nobody, found by somebody:** no one says what it is for. Gourds lie at the village's water place, and one
  floats off when it is dropped in the shallows. A child there swims holding one. The first crew to try it has a story.
- **How it would go**, in ten lines, for the table: `docs/design/paper/P18-a-gourd-over-the-side.md`.

## What to build, in this order

1. **The ship stopped beside a swimmer** (S to M, plain C# first): backed oars, and a mark of how near she can be brought. The bar: aboard
   within five minutes in half of these falls, fresh and strong. If she can't be, a float on the ship only makes the wait longer.
2. **Nobody waits with the sail down** (S): the one in the water calls "row!", so a raft's crew learns the oars are the answer.
3. **The gourd** (S, needs Unity for the hold and how it is seen), if 1 holds and P18 is liked.

## How it was tried, and what it can't tell

`core/Experiments/E1687` (`dotnet run -c Release --project core/Experiments/E1687 -- <folder>`, under a minute). The boats are the game's whole
raft and ship on its own sea: 180 returns of five minutes, kept in `paths.txt` (half an hour to make again), 30 to a boat and
wind; over them #1662's thousand places give the course and the beach. Every number is in `measure.txt`.

- **The ship's figures are a plain helmsman's**: one person sends her for the mate, and lets her lie when near. A good one would do
  better than 9 in 100; how much is item 1. By sail she was tried at one delay only, and never got back.
- The mate swims straight for the boat or the float at 1.2 m/s; at 1.6 the ship loses 94 for 100 with nothing thrown. The throw goes
  where it is meant. The crew always knows where the mate is, which at 100 m in waves they may not.
- The lifts are by common weights of wood, gourd and flax; the game has none. Currents carry all alike (#1688) and are left out.
- Six courses stand for a thousand, so a figure is good to about ten in a hundred.
