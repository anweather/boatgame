# B61. Land and sea breezes: off the island at dawn, onto it in the afternoon

**Size:** M · **Milestone:** M1 · **Needs:** B55 (the home waters)

## Goal

The user, 2026-11-17: "glassy calm, fog and land breezes, write them up."

Near an island the wind follows the day. In the afternoon the land is
warmer than the sea and a **sea breeze** blows onto the shore; at night
and at dawn the land is cooler and a **land breeze** blows off it. Every
sailing people used it: out of harbour on the dawn breeze, home on the
afternoon one. It also answers a problem the game has (B21, Q3 in
`docs/ROADMAP.md`): the wind that brings you to the village pins you
there.

## Now

- The wind at a place is the weather's (`WeatherCells`, D11), eased in
  the home waters (`Storms.Calmed`, B55), with the storms' wind over it
  and the starting wind (B35) in place of all of it until the crew lands.
- A day is 20 minutes by default (B50): dawn, noon and dusk come quickly.

## Build

1. **Each island has a breeze of its own**, added to the weather's wind
   near it: onshore (from the sea toward the island's middle) from late
   morning to dusk, strongest in mid-afternoon; offshore from late
   evening to an hour after dawn, strongest just before dawn; a still
   spell between them. Settings beside the pace's: how strong (default:
   at most wind level 2 onshore, 1.5 offshore), how far out it reaches
   (default 3 km from the shore, fading to nothing), the hours. A high
   island's is full; an atoll's and a cay's half; an islet none.
2. **The weather's wind wins** when it is strong: the breeze fades away
   as the weather's own wind rises from wind level 2 to 4. In a storm,
   none.
3. **Its warning signs:** the sea breeze is heralded by heaped clouds
   building over the island in the late morning and a line of darker
   water moving out from the shore; the land breeze by the village's
   smoke leaning out to sea and the water darkening near the shore first.
4. The starting wind (B35) is unchanged and still wins until the crew has
   landed.
5. `tools/weather.mjs` reports the breeze at a place by hour; a second
   player takes the host's; a save keeps the settings. "Land breeze" and
   "Sea breeze" in the glossary, a line in D11's "As built", every setting
   in `unity/docs/weather-and-storms.md`.

## Done when

- At the village's dock, over one day on a day of light weather (the
  weather's own wind under level 2): the wind's direction and speed every
  game hour (a table): offshore (within 45 degrees of straight off the
  island) from 2 hours before dawn to an hour after; onshore from 2 hours
  after noon to dusk. On a day when the weather blows level 4, the breeze
  adds under 10% to it.
- 3 km out the breeze is under a fifth of its strength at the shore; 5 km
  out none.
- **Leaving the village under sail, by script:** at dawn, the raft
  untied at the dock with its sail up and nobody rowing reaches about 600 m
  from the dock within 6 minutes (number; the user's answer, 2026-11-17). In the afternoon it does not (it is
  blown back or stays), and sailing in to the dock then works (number).
- The first trip's lines in the scripted run unchanged but for what the
  breeze changes after landing, said line by line.
- Two players (`pace.mjs net`); a save keeps the settings; the
  always-checks; frame rate (the 7% rule); lint clean.

## Not in this task

- Deciding the leaving-the-village question (B21): this gives a way out;
  the user decides whether it is the answer.
- Choosing the final numbers: the user's, by playing.

## The user's answer (2026-11-17)

The raft could not reach 1 km under the spec's numbers. Of the Mac builder's options the user chose (b), a
stronger, longer land breeze: "Stronger longer land breeze is fine. I like that approach." About wind level 3
offshore, blowing until about 11:00 and taking the morning's still spell. The "Done when" lines stand, with these
numbers; the branch `task/B61-land-and-sea-breezes` (00d9385) is the start.

The second answer (2026-11-17): at that breeze the raft leaving the dock at dawn made 589 m in 6 minutes, not
1 km (154, 312, 431, 495, 527 and 589 m at minutes 1 to 6). Of the options (about 600 m; about 9 minutes; a land
breeze blowing past 13:00; a faster raft) the user chose "Accept ~600 m". The dawn sail-out's target is now about
600 m in 6 minutes; no other line changes.
