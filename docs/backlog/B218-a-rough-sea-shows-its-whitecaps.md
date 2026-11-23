# B218. A rough sea shows it: whitecaps grow with the wind

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B155**

## Goal

B155's danger is paddling head into a sea at wind level 3 or more. Under a storm the sky warns of it, but whitecaps
do not grow from level 2.1 to 3.6 (1.1% of the sea against 1.4%), so a rough sea under a clear sky gives no warning,
against D2 ("every danger has a warning sign"). At sea whitecaps go from scattered at a moderate breeze to
everywhere in a strong one: a few percent of the sea at level 2, many times that at level 4.

## Build

1. The share of the sea in whitecaps rises steeply with the wind where you are (and with the wind sea's age): read
   at a glance from the beach and from the canoe as "too rough to paddle out".
2. Streaks of foam down the wind from level 4 up.

## Done when

- The whitecap share at wind levels 1 to 6, before and after; pictures from the village beach at levels 2, 3 and 4.
- The frame-rate views within 7%; the check layers the change touches.
