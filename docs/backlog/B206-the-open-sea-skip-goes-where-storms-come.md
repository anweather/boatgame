# B206. The open-sea skip goes where storms come

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by T25**

## Goal

The debug panel's open-sea skip (F9) lands about 3.7 km from the home island, inside the home waters, where storms
never come overhead. The user playtests storms with it, so it should land in open sea (about 12 km out, as
film-weather.mjs --met does), on the seed's own fixed spot (D2).

## Done when

- The skip's landing, its distance from home, and a storm met there with --met from that spot.
- The check layers the change touches.
