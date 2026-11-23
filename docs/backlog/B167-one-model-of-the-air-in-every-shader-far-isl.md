# B167. One model of the air in every shader (far islands no longer float)

**Size:** M · **Milestone:** M1 · **Needs:** B166

## Goal

From the architecture review (`docs/studies/architecture-review.md`, §6, step 2; the user, 2026-11-20: "that's the plan"). The user favours ports and adapters: complex parts behind a narrow port, composed, not reached through globals. A refactor: nothing the player sees or feels changes unless the step says so, and the checks prove it.

- **What**: `Air.hlsl` with `Aired(color, worldPos)` and `EarthBent`. Every shader in §4a calls it.
  `IntoHorizonHaze` uses the same extinction at the distance where the ray meets the curved sea.
  The sky's murk uses `AirSeen` along the ray. There is one earth radius.
- **Gain**: fixes the bug the user saw, and four fade models become one. The fog rules in C#
  (`ShapeLeft`, glow, "is the island in sight") then match what is drawn, which D2's "learn to read
  the warning" depends on.
- **Risk**: medium. The look changes on purpose, so it needs pictures before and after, and a call on
  how much horizon haze to keep. URP's Lit sail still reads `unity_FogColor`, so keep it filled.
- **Size**: M, about 15 shader files, 200-350 lines.
- **Proof**: shots before and after on every haze view (fair sea, far islands, forest far, fog bank,
  storm, dusk, underwater); the frame meter on the sea and island views (this removes one screen
  read a sea pixel at most); the tour hash unchanged, since drawing doesn't touch play.

## Also (found by B164)

Between 1 and 2 km off the home island its palms, huts and dock still take the scene's thicker fog while the ground under them takes the far air, so they look paler than the ground. One air for the whole scene fixes it; the rain and storm looks the user approved must look the same after (pictures side by side), or any change is shown to the user.
