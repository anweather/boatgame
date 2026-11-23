# B108. Lightning varies by storm

**Size:** S · **Milestone:** M1

## Goal

The user, 2026-11-18 (B07's question: every storm flashes about every 7 s at its height): vary it by
storm. Some flash often, some rarely or not at all; great storms the most. Fixed by the seed (D2), and
readable: a storm's flashing is a sign of its strength.

## Build

1. Each storm's lightning rate set by its kind and strength (from none for a weak rain squall to every few
   seconds in a great storm's heart), rising and falling with its life.

## Done when

- By script over a game day: each storm seen, its kind, strength and flashes a minute at its height.
- The check layers the change touches.
