# What's up with Video Game Solar Systems? (Outer Wilds and Kerbal Space Program on precision and scale)

- **Link:** https://youtu.be/aXQw-UVmInE
- **Channel:** xen-42 (20.8k followers), a modder of Outer Wilds who is making his own space game; the KSP side is
  from the KSP developers' 2013 talk and his own look inside the game with a mod.
- **Numbers:** 548,000 views, 18,700 likes (3.4% of views), 990 comments, 10 min 16 s, uploaded 2025-03-30.
- **Why picked:** the second `world` note. The first (TED-Ed) read real wayfinding; the curator asked for a different
  channel and question, and named floating origin and precision on large maps as one. Four searches (open-world
  streaming talks, floating origin, Hokule'a's navigation, planet-scale worlds) turned up GDC design talks with
  nothing on streaming, floating-origin plug-in demos of a few hundred views, two short wayfinding clips (StarTalk,
  Great Big Story) close to the first note, and this. It is by far the best received on the technical question
  (half a million views, 3.4% likes), short, from a channel no note has read, and compares two shipped Unity games
  that solved the same problem two ways, which is our engine and our problem.
- **Tags:** world-size, on-rails, far-precision, shader-time

## What it teaches

- **Floats lose precision as they grow (2:12 to 2:58).** Unity keeps positions in single floats. KSP's developers
  saw it spoil play once the ship was 20 km from the scene's centre.
- **Floating origin (3:00 to 3:55).** The scene's centre is moved to stay near the player, so everything near the
  eye is worked out in small numbers. Both games do it to velocity as well: the world is moved past the player, not
  the player through it. Outer Wilds does it continuously (when you jump, you push the planet away); KSP with
  wider margins, re-centring only when the ship has gone some way.
- **Far things still drift (4:03 to 4:40).** Outer Wilds leaves the far planets' error alone: fly far from the sun
  and they jitter off their orbits. It can, because the game resets every 22 minutes. KSP cannot (a save lasts years,
  with time sped up), so it keeps positions in doubles.
- **Seeing far and near at once (5:08 to 6:30).** A camera trades how far it sees against how well it sees near.
  Outer Wilds draws only to about 40 km and swaps a planet nearing that for a small copy placed nearer, a forced
  perspective. KSP uses two cameras, a near one for the ship and the ground and a far one behind it for small copies
  of the planets, drawn one over the other.
- **On rails, not stepped (6:47 to 8:20).** Outer Wilds steps everything, planets too, from the last frame, so
  error piles up. KSP steps only the ship being flown; the planets are on rails, their place a sum of the time
  along their orbit, so nothing piles up and the save keeps only the time and the orbits, not the places.
- **Only what matters pulls (8:52 to 9:35).** KSP's ship feels one body's gravity at a time (its sphere of
  influence); Outer Wilds' player feels everything near, so a passing moon can lift you off the ground: a
  simplification chosen against a richer world, each for its game.

## Against ours

Ours is the world's size and wrap (`Scripts/World/World.cs`, W02's issue #89), the far view
(`Scripts/Far/Reach.cs`, `Far/CLAUDE.md`), the sea's phases (`Sea/SeaWaves.cs`, ADR 0012), the clock
(`World/GameClock.cs`), the traders' lanes (`IslandMaker/WorldSites.cs`), the camera (`Play/Editor/CameraPart.cs`),
and the open task for a floating origin (F38, #814).

- **Ahead (on rails, everywhere it can be):** KSP's planets-on-rails is our rule (D2): the waves are sums of time
  with each wave's phase worked out in double at a place near the eye (`SeaWaves.Advance`, ADR 0012), the weather's
  systems, fronts, fog and calms are sums of the seed and the time, the traders sail their lanes as a sum of the
  clock (`WorldSites`, a lerp between ports by time), and `GameClock.Now` is a double. A save need keep only the
  time for all of these, as KSP's does for its planets; and two players get the same sea and sky from the same clock.
- **Ahead (a world that stays small):** the world is 240 by 120 km and wraps east to west, so no place is more than
  about 123 km from the centre; W02's plan moves a boat crossing the seam back by the circumference with everything
  near it, so numbers never grow with a long voyage. KSP's millions of kilometres need doubles everywhere; ours do
  not. (The in-play check of the seam crossing is W02's, still open.)
- **Level (small copies drawn nearer):** past `DrawnAt` (7 km) every far island is drawn nearer and smaller
  (`Air.hlsl`'s `EarthBent`), Outer Wilds' forced perspective, and each island hands over from itself to its far
  shape across a band (`Reach.ShownFrom`, F40). We use one camera (0.05 m to 525 km), not KSP's two; nothing found
  says ours fights for depth, and the far shapes brought within 7 km make it easier.
- **Level (numbers kept local in the shaders):** the land shader reads its patterns from the island's middle, not
  the world's (F35), and the sea measures its waves from the mesh's place; the same idea as a floating origin, done
  by hand where it was seen to break.
- **Behind (a floating origin):** neither game would ship without one and we have none yet: the scene's numbers near
  the eye are the world's, about 101,000 m at Mawas, where a position holds to about 8 mm; the user saw the hands
  flicker there. Already a task, F38 (#814, ready), not an experiment. One point from the video for it: Outer Wilds
  re-centres continuously and KSP by steps with wide margins; F38 chose steps. In co-op the host's physics also runs
  the other crews' boats, and two crews far apart cannot both be near one centre; F38's builder should say how a
  far crew's boat is kept in small numbers on the host.
- **Behind (time in the shaders):** the CPU's clock is a double and the small waves' compute is handed it wrapped
  every 120 s (`SmallWaves.Loop`), but 17 shader files (the flames' flipbook, smoke, coals, the grass's firelight,
  the ice wall, the reef, the trees, the underwater light) read Unity's `_Time.y`, a float that grows for as long as
  the game runs. It is KSP's "the save lasts years" in time instead of space: a host left running a day makes the
  fire's flipbook count (about 1.4 million) hold only to an eighth of a frame. Nobody has measured when it shows.
  Experiment #1164.
- **Not for us:** Outer Wilds' accepted drift of far things: our sessions do not reset, and our far things are sums
  of the time, so they cannot drift.
- **Not for us:** many pulls at once (Outer Wilds' gravity): we have one sea, one wind and one gravity; the nearest
  analogue, which wave or storm a boat feels, is already a sum over what is near.

## Experiments

- #1164: do our shaders that run on Unity's own float time (the flames' flipbook, smoke, the grass's firelight, the
  ice wall, the reef, 17 files) begin to step or stutter after hours of a session, and do they need a wrapped clock
  as the small waves have?
- Floating origin itself: already F38 (#814), a ready task; no experiment filed. The co-op point above is for its
  builder.
