# B228. A wave master for each domain: far apart, each player masters their own sea

**Size:** M · **Milestone:** M1 · **Needs:** B145, B171 · **The user, 2026-11-21 (D19)**

## Goal

D19: the sea round a player is their domain and their machine its wave master. Far apart, each player masters their
own; together, one master, picked by the fixed rule (the host if among them, else the lowest player number).

## Build

1. Domains: players within a distance of each other (start at 2 km, a setting) share one; the domains worked out
   each second from the players' places, the same on every machine.
2. The master of a domain works out its sea (the wave set at its own place, as `WeatherAhead.HighestSea` can for
   any place) and the boats in it, and sends them; the others draw and ride the master's sea and boats there.
3. A machine with no player in a domain does not compute it.
4. Glossary: **domain** and **wave master** before they are used; the net's topic file says how it works.

## Done when

- `net.mjs` two players 10 km apart, one in a great storm (B145's case): each rides its own domain's sea, both
  machines agree on both rafts within the two-player check's distance; the CPU of a second domain measured.
- The check layers the change touches, two players included.
