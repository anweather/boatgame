# B294. Held weapons: a boat hook and an oar fend off and strike, by the swing of the hand (D24)

**Size:** M · **Milestone:** M4 · **Needs:** none · **From the design session, the user's answers of 2026-11-23**

## Goal

D24: combat is physical. A weapon is a thing a hand holds and holding it decides the controls (D7). The boat hook
and an oar fend off (push a boat or a creature away) and strike; a hit is where it met a body and how fast,
never a roll. Harm shows on the body: struck hard, a sailor is knocked down (B296).

## Build

1. In the core: the held thing's tip follows the hand; a push of about 300 N at the tip against what it meets,
   through that body's physics (another boat is pushed off).
2. A strike's harm from the tip's speed at the hit; past a mark it knocks a sailor down.
3. In Unity: held, swung, the hit's sound.

## Done when

- Fending off a drifting canoe with the hook moves it by the push, not by a teleport.
- A slow touch harms nothing; a fast swing past the mark knocks down.
- No new button: holding the hook decides the controls.
- `dotnet test core`; a clip.

## Not in this task

- Harpoons (B297). Players hurting players (B299).
