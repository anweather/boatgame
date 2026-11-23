# B297. The ship's bow harpoon gun: a big crossbow held like the wheel, firing a harpoon on a line that tows (D24)

**Size:** M · **Milestone:** M4 · **Needs:** B294 · **From the design session, the user's answers of 2026-11-23**

## Goal

The user (2026-11-23): the ship's mounted weapon is a bow harpoon gun, cannons later. A big crossbow on the bow,
taken by a hand as the wheel is (D7), aimed by where the hand turns it, firing a harpoon on a line: it hunts big
creatures and can pin or tow a raider. A struck thing tows the ship; towed, she heels toward the line.

## Build

1. In the core: the harpoon about 5 kg at 40 m/s along the gun's aim, falling as anything thrown; it holds in what
   it strikes; its line (about 60 m) a stiff damped spring to the bow, as the anchor's.
2. The line's pull through both bodies, so a big creature tows the ship and she heels toward it; cut free by a hand.
3. Reloaded by a hand in about 10 s; in Unity drawn, aimed, the line seen.

## Done when

- Fired along its aim, it falls as a thrown thing does and lands where a test says.
- A line made fast to a heavy towed thing pulls the ship toward it and heels her toward the line.
- Cut free, the pull stops.
- `dotnet test core`; a clip.

## Not in this task

- Cannons (B300).
