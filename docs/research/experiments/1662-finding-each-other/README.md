# #1662: friends who find each other again

**The question:** when friends are parted, how long are they apart, and what brings them together: a fire on the beach, or a
passage that may hurry while the one ashore waits?

**The answer: the hurry gives back the minutes, the fire gives them something to steer by. Take both.** On the ship they
bring the middle parting from 17 minutes to under 8. On the raft they bring it from 37 to about 12½, which is **not** under
eight; it gets there (7.9) only if the hurry also holds its 8 times until land is 1 km off and the crew sails straight for
the beach instead of turning back to look in the water. No fire, torch, horn or mark alone takes off more than about two minutes.

![One parting by raft at night, as it is and with a fire and the hurry](map.png)

## How it was tried

`core/Experiments/E1662` (`dotnet run -c Release --project core/Experiments/E1662 -- <folder> [places a world]`, about a
minute and a half). A thousand places in open water within 37 km of home, a hundred in each of ten worlds, the same thousand
every time. A sailor goes under with the boat 100 m off and wakes, 94 s later, on the beach `WashUpPlan`'s rule gives. The
boat has sailed on meanwhile; she turns back, looks in the water for two minutes, makes for the shore the crew takes for
the nearest, and goes along it, then round the next island. The day runs on (20 minutes, so no night lasts over ten).
They are together at 26 m. `measure.txt` has every number.

**How far things are seen**, metres:

| | Day | Night | Fog | From |
|---|---|---|---|---|
| a sailor on the beach | 620 | 80 | 40 | three pixels of 1080; the night's figure is a guess |
| the raft | 1,550 | 200 | 40 | the same |
| the ship | 8,000 | 1,000 | 40 | the same |
| a torch | none | 1,010 | 100 | the village fire's 2.7 km, by the flame's width |
| a driftwood fire | 1,380 of smoke; 2,200 with weed on it | 1,580 | 100 | the same; the smoke by its width and the air |

## A thousand partings

The beach is 2.9 km from where they went under in the middle case, 5.4 km for one in ten. In about a quarter another island
is nearly as near. Minutes apart, the middle one; in brackets, how many in a hundred have not met in an hour:

| | Raft, day | Raft, night | Raft, fog | Ship, day | Ship, night | Ship, fog |
|---|---|---|---|---|---|---|
| **as it is** | 36.8 (17) | 35.6 (18) | 36.9 (17) | 17.0 (6) | 17.2 (9) | 17.1 (6) |
| a driftwood fire | 34.6 (16) | 34.4 (16) | 34.6 (16) | 15.5 (5) | 15.4 (5) | 15.5 (5) |
| a torch swung | 34.4 (16) | 34.4 (16) | 34.5 (16) | 15.5 (5) | 15.5 (5) | 15.5 (5) |
| the horn, a shout back | 36.8 (17) | 35.6 (18) | 36.9 (17) | 17.0 (6) | 17.2 (9) | 17.1 (6) |
| the horn, a horn ashore back | 34.8 (16) | 34.6 (17) | 35.1 (17) | 15.5 (5) | 15.6 (5) | 15.6 (5) |
| waking nearest the boat | 36.8 (16) | 35.6 (18) | 37.0 (17) | 17.0 (6) | 17.6 (9) | 17.1 (7) |
| **the passage hurried** | 12.9 (3) | 13.2 (3) | 13.1 (3) | 8.2 (2) | 8.0 (3) | 8.3 (2) |
| a mark: under the highest hill | 36.8 (17) | 36.0 (19) | 37.7 (18) | 16.8 (7) | 17.1 (7) | 17.1 (7) |
| **fire and hurry** | 12.6 (3) | 12.5 (3) | 11.6 (3) | **7.8** (0) | **7.7** (0) | **7.5** (0) |
| everything but the mark | 12.6 (3) | 12.5 (3) | 11.7 (3) | 7.8 (0) | 7.7 (0) | 7.5 (0) |
| fire and hurry, 8 times to 1 km off | 11.3 (2) | 11.1 (2) | 10.3 (2) | 6.7 (0) | 6.7 (0) | 6.5 (0) |
| the same, and the crew goes straight there | **7.9** (3) | **7.9** (3) | **7.9** (3) | 4.3 (0) | 4.3 (0) | 4.6 (0) |

Minutes with nothing to go by, neither seeing nor hearing a sign of the other (the middle one): by raft in the day 26.8 as it
is, 15.6 with the fire, 8.2 with the hurry, **5.4 with both**; on the ship 8.4 and **3.1**.

- **It is the sailing that is long, not the looking.** The raft makes 1.7 m/s, so 2.9 km is 28 minutes before anyone looks.
- **The fire's worth is in the blank minutes, and in the bad evenings.** Alone it takes 2 minutes off the raft's parting but
  11 off the time with nothing to go by; with the hurry it takes the ship's "never met" from 2 or 3 in a hundred to about 1 in 500.
- **One in ten still takes long**: 37 minutes on the raft and 20 on the ship with both. Those are the ones where the crew
  tries the wrong island first.
- **The horn does nothing here:** it carries 163 m on a fair day, and by then the boat has been seen.
- **Waking nearest the boat does nothing:** she is a few hundred metres off, so it is the same beach.
- **Fog hardly matters:** it lasts 3 to 10 minutes and the raft needs 28 to get there.
- **Against the wind, rowed,** the raft's middle parting is over an hour (75 in 100 never meet); 25 minutes with both.

## Two boats that lose each other

300 m apart, both sailing on their own way until somebody looks round, then both turning for where they last saw each other.
All of them meet again within the hour. Minutes apart, the middle one, by how long they sailed on (5, 10 and 20 minutes):

| | As it is | A torch up | The horn blown |
|---|---|---|---|
| two rafts, fog | 9.9, 14.3, 15.0 | 8.5, 9.2, 9.2 | 9.6, 13.9, 14.4 |
| two rafts, night | 5.6, 5.6, 5.6 | **1.4, 1.4, 1.4** | 5.6, 5.6, 5.6 |
| two ships, fog | 8.2, 10.0, 10.0 | 8.1, 9.9, 9.9 | 7.8, 8.7, 8.7 |
| two ships, night | 0.5 | 0.5 | 0.5 |

Nothing is needed here: the night is ten minutes at most, the fog the same, and a torch stood on the deck keeps two rafts in
sight of each other all night. That torch is already in the game.

## Is it still an adventure?

By these sums the empty sailing goes and the looking stays: land ahead still stops the hurry (250 m off by raft, 440 by
ship), the search along a shore is at the common pace, and the crew still has to choose an island, since the fire is seen from
2.2 km at most and the middle beach is 2.9 km off. The one ashore has wood to find, a fire to rub alight and a reason to sit.
Whether it *feels* so is for the table: `docs/design/paper/P17-finding-each-other.md`.

## What was built, off

Plain rules with tests; nothing in play reads them yet.

- `Land/BeachFire` (`-beach-fire`): three pieces of driftwood within a metre, two of them rubbed (a piece in each hand, 20 s)
  until they catch, ten minutes' burning a piece, killed by rain; how far its glow and smoke are seen. Hands and things
  only: no new button (D7).
- `Play/HurryAshore` (`-hurry-ashore`): a mate who sits ashore counts as one who sits aboard; anyone standing, or any real
  danger, stops it as now. While one waits, 8 times holds until land is 1 km off.

## What it can't tell

- The crew here behaves the same way every time; the two minutes of looking and the wrong guesses (up to a quarter off) are
  mine. With perfect guessing the raft still takes 36.4 minutes; with guesses twice as bad 37.9, and 27 in 100 never meet.
- How far a sailor or a dark boat shows by night is a guess, and so is how wide a small fire's smoke is.
- The islands are the plan's own, with the grown home; the generated ones (`-made-islands`) were not tried.
- **Driftwood is not everywhere:** of 60 of these beaches the third nearest piece is 41 m off in the middle case, but 11 are on
  islands without three pieces. The real task would have to lay three on every such shore, from the seed.
- A torch comes ashore only if it was in the hand, and out: it would need the fire first.

**Verdict: take it**, after the table. The real task: the hurry's rule in `Hurrying` (S), then the fire (M: driftwood a hand can
take, the rubbing, the smoke's white puffs so that grey smoke still means a village, D16, and the network).
