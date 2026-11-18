# B74. The glass sea reflects: clouds a little, the stars at night, far lightning faintly

**Size:** M · **Milestone:** M1 · **Needs:** B65 (the sea in a calm)

## Goal

The user, 2026-11-17, on the glass sea (B65): "If lightning is super far
away, we shouldn't see it reflect across the entire sea; it should only
have a slight reflection. The glass should reflect the clouds in the sky
some, maybe not like a full mirror, but it should reflect. And then at
night I really want to see the glass sea reflect the stars in the sky.
That'll be a really cool effect."

Today (B65's log): in glass the whole sea brightens for a tenth of a
second 8 to 10 times in 80 s, lined up with lightning from storms 16 to 60
km off.

## Build

1. **Far lightning:** a flash shows in the water only as a faint glow
   toward its own direction, fading with distance; a storm 16 km or more
   off never lights the whole sea. Near lightning is unchanged.
2. **Clouds and sky:** the glass reflects them clearly but not as a full
   mirror: strongest at a low angle toward the horizon, weaker looking
   down, with the sea's own colour under it. Not as a perfect copy.
3. **The stars:** at night on glass, the stars, the moon and the small
   moon show in the water, steady while it is glass, breaking up as the
   small waves return.
4. The same function for every machine (D2); looks only.

## Done when

- By script on glass (`tools/calm.mjs`, or B73's skip point): over 80 s
  with storms 16 to 60 km off, no frame where the whole sea's brightness
  jumps by more than 2% (numbers); a near strike still lights the water.
- The reflection's strength looking toward the horizon and looking down
  (numbers), and pictures by day and at dusk beside the sky
  (`docs/backlog/pictures/B74/`).
- At night on glass: stars counted in the water in a view toward the
  horizon (at least half as many as in the sky above it, in the same
  span), and a picture; with a light wind, the same count drops.
- Frame rate on glass and on a normal sea; the check layers the change
  touches.
