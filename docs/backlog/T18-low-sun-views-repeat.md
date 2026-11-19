# T18. Low-sun views come out the same every time

**Size:** S · **Milestone:** process

## Goal

Found by B92: the same close-up view at dawn comes out sun-lit or under cloud depending on what was
drawn before it in the run, and between Editor sessions, so a before-and-after at low sun is
unreliable (B85's pictures and B92's first "before" disagree). Likely the clouds kept over frames, the
cloud-shadow map or the ambient probe carrying over from the view before.

## Build

1. Find what carries over between views in `tools/sky.mjs` and the picture tools (history, shadow map,
   probe, the clock) and reset or settle it per view, so a view depends only on its own settings.

## Done when

- One low-sun views file run three times, in two orders, in two Editor sessions: the pictures within a
  small difference of each other (say the mean brightness within 2%).
