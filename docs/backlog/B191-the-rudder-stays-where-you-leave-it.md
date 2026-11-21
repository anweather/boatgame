# B191. The rudder stays where you leave it

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user's playtest of 0.0.8**

## Goal

The user: "Being able to set the rudder in place would be nice. It's kind of annoying that I can't. Maybe locking
the rudder could be an upgrade for the boat later, but it'd be nice to have it now." Let go of the tiller (the
steering oar) and it stays where it was set, so you can trim the sail or walk the deck on a steady course. No new
button (D7): letting go is the set.

## Build

1. Letting go of the tiller leaves it where it is; taking it up again steers from there. The sea and the wind still
   push the boat off course as the hull and sail would.
2. Shared and saved; the same on every machine.

## Done when

- A scripted test: set the tiller 10 degrees, let go, walk to the mast: the tiller holds within 1 degree for a
  minute; the heading the boat holds in a steady wind.
- The check layers the change touches.

## Not in this task

A lashing as a later upgrade (the user's idea): a story task if wanted.
