# B193. Far foam sits on the waves you see

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user's playtest of 0.0.8**

## Goal

The user: "The foam kind of rides on top of waves in the distance that you don't actually see... is it an LOD
thing? The foam doesn't look like foam, or the mist like mist." Far off, the foam and the spray move on wave shapes
that are not drawn there, so they float over a smoother sea.

## Build

1. Find where the foam's and the spray's waves and the drawn sea's waves part with distance (the levels of detail).
2. Far foam and spray follow the waves drawn there, and fade as the waves they belong to fade.

## Done when

- Pictures and a short film looking out from the deck, fair and fresh sea, before and after.
- The frame rate; the check layers the change touches.
