# B240. Jumping off the boat only into deep water

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user's playtest of 0.0.10**

## Goal

The user: "The jumping off the boat is still weird. Should only work in deeper water." Jumping off the side
throws the player overboard even in the shallows and on the beach, where it looks wrong.

## Build

1. Reproduce: jump off the raft at the dock, in the shallows, beached, and in open water; film each.
2. The jump that sends you overboard only where the water under that side is deep enough to swim (about 1.5 m);
   elsewhere a jump off the edge is an ordinary hop down onto the sand or into the shallows, on your feet.

## Done when

- The film before and after in the four places.
- The check layers the change touches; two players, the joiner jumping off too.

## Changed by the user (2026-11-22): this replaces the Build above

The user: "We're being a little bit too aggressive with me walking onto the boat... you can jump freely off the
boat if you want; if you're in deep enough water you'll dive, otherwise you just normally hop off the boat. We
can add a little bit of stickiness to the edge so you don't accidentally slide off or fall off when you're not
intending to."

1. Jump at the edge: always allowed. Water about 1.5 m deep or more under you: a dive. Shallower, sand or the
   dock: an ordinary hop off, landing on your feet.
2. Walking: the deck's edge holds you a little (a soft lip), so walking onto the boat, moving about it and the
   boat's rolling never tip you off by accident. Only a jump, or a strong gust with empty hands (B103), takes you
   over.

Done when: films of a dive in deep water, a hop off at the dock, in the shallows and onto the beach, and walking
the deck's edge in a swell without falling off.
