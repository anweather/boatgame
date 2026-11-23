# B96. Plants inland: bushes, ferns, screwpines

**Size:** S · **Milestone:** M1 · **Needs:** B95

## Goal

The user, 2026-11-18: the island "sticks out like a prototype asset": a flat green. "We spent a lot of
time on the sky and the water ... I don't want photo realism, but I want the grass and the island to fit
the theme." The look: match the sky and sea (soft, true to life in colour and light, simplified shapes;
not photoreal). Frame rate within the 7% rule. More plant variety, set by place (this: behind the beach and inland).

## Build

1. Behind the beach: low bushes, some flowering, and screwpines on stilt roots. Inland: ferns and
   denser growth in valleys and under palms; the hilltop open grass. Reuse B95's placing and building.

Split it (the user, 2026-11-18): the placing or the rule in plain C# the core builds, with its counts or
numbers proved by `dotnet test core` (a cloud builder can do that part); the drawing in Unity after.

## Done when

- Pictures: behind the beach, a valley, the path up the hill (B81 kept clear); counts by island kind.
- Frame rate on the island views (the 7% rule); the check layers the change touches.
