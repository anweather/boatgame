# B131. Sit down together to hurry a long passage

**Size:** M · **Milestone:** M1 · **Needs:** B120

## Goal

The user, 2026-11-18: long sails can feel too slow and boring. When everyone aboard sits down, the
crew is agreeing to let time pass: the whole game speeds up so the passage goes by faster. Anything
that needs the crew stops it at once: a squall coming, land or a reef ahead, a collision. Steering
still works while it is fast, and anyone can stop it by standing up.

## Build

1. When every crew member aboard (every player on the boat, at least one) is sitting (B120's rest), the
   game's clock runs faster for everyone in the session: it eases up over a few seconds to a top speed
   (try 4x), the sea, weather, sky and the boat's physics together (the shared clock, D3/D17: the host
   decides and all follow; physics stepped so the raft behaves as at 1x). Steering, the sheet and the
   other hands still work.
2. It drops back to 1x at once (eased over a second) when anyone stands or leaves the boat, or the game
   sees a reason the crew must act: a warning sign begins (a gust band, a storm's first signs, a fog bank,
   a calm's edge), land, a reef or surf is ahead within a safe distance at the boat's speed, the boat
   touches anything or tips past a set angle, water comes aboard, or night or dawn begins. The same
   reason cannot restart it until the crew stands and sits again.
3. A sign in the world, not words: the wake and the wind lines stretch, the sky moves faster; the
   sound eases up in pitch slightly. Note it in D7's ADR with the rest key (B120).

## Done when

- By script: two players sit on the raft at sea, the clock reaches its top speed; then each stop reason
  in turn (a gust band, land ahead, standing up) drops it to 1x, and the time and place it stopped.
- The two-player check (both clocks agree, the raft within a metre); the quick scripted run unchanged
  when nobody sits.
